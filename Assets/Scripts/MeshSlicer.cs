using System.Collections.Generic;
using UnityEngine;

// Cuts a mesh in two along a plane and closes the holes with a flat "flesh" face.
// The lists are reused, so a cut creates almost no garbage.
public static class MeshSlicer
{
    private class Half
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<List<int>> Triangles = new List<List<int>>();
        public int[] Map = new int[0];

        public void Reset(int vertexCount, int subMeshCount)
        {
            Vertices.Clear();
            Normals.Clear();
            while (Triangles.Count < subMeshCount) Triangles.Add(new List<int>());
            foreach (List<int> list in Triangles) list.Clear();
            if (Map.Length < vertexCount) Map = new int[vertexCount];
            for (int i = 0; i < vertexCount; i++) Map[i] = -1;
        }

        public int Add(Vector3 vertex, Vector3 normal)
        {
            Vertices.Add(vertex);
            Normals.Add(normal);
            return Vertices.Count - 1;
        }

        public int AddShared(int sourceIndex)
        {
            if (Map[sourceIndex] < 0) Map[sourceIndex] = Add(sourceVertices[sourceIndex], sourceNormals[sourceIndex]);
            return Map[sourceIndex];
        }
    }

    private static readonly List<Vector3> sourceVertices = new List<Vector3>();
    private static readonly List<Vector3> sourceNormals = new List<Vector3>();
    private static readonly List<int> sourceTriangles = new List<int>();
    private static readonly List<float> distances = new List<float>();
    private static readonly List<Vector3> cutStarts = new List<Vector3>();
    private static readonly List<Vector3> cutEnds = new List<Vector3>();
    private static readonly List<Vector3> loop = new List<Vector3>();
    private static readonly Dictionary<Vector3, int> nextCut = new Dictionary<Vector3, int>();
    private static readonly Half front = new Half();
    private static readonly Half back = new Half();

    // capSubMesh is the material slot used for the cut face. Returns false when the plane misses the mesh.
    // The two meshes are centred on their own middle; the offsets say where that middle was.
    public static bool Slice(Mesh source, int capSubMesh, Vector3 planePoint, Vector3 planeNormal,
        Mesh frontMesh, Mesh backMesh, out Vector3 frontOffset, out Vector3 backOffset)
    {
        frontOffset = backOffset = Vector3.zero;
        source.GetVertices(sourceVertices);
        source.GetNormals(sourceNormals);
        int subMeshCount = Mathf.Max(source.subMeshCount, capSubMesh + 1);

        distances.Clear();
        bool anyFront = false, anyBack = false;
        for (int i = 0; i < sourceVertices.Count; i++)
        {
            float distance = Vector3.Dot(sourceVertices[i] - planePoint, planeNormal);
            distances.Add(distance);
            if (distance >= 0f) anyFront = true;
            else anyBack = true;
        }
        if (!anyFront || !anyBack) return false;

        front.Reset(sourceVertices.Count, subMeshCount);
        back.Reset(sourceVertices.Count, subMeshCount);
        cutStarts.Clear();
        cutEnds.Clear();

        for (int subMesh = 0; subMesh < source.subMeshCount; subMesh++)
        {
            source.GetTriangles(sourceTriangles, subMesh);
            for (int i = 0; i < sourceTriangles.Count; i += 3)
            {
                CutTriangle(sourceTriangles[i], sourceTriangles[i + 1], sourceTriangles[i + 2], subMesh);
            }
        }

        CloseHoles(capSubMesh, planeNormal);
        frontOffset = Build(front, frontMesh, subMeshCount);
        backOffset = Build(back, backMesh, subMeshCount);
        return true;
    }

    private static void CutTriangle(int a, int b, int c, int subMesh)
    {
        bool frontA = distances[a] >= 0f, frontB = distances[b] >= 0f, frontC = distances[c] >= 0f;
        if (frontA == frontB && frontB == frontC)
        {
            Half side = frontA ? front : back;
            AddTriangle(side.Triangles[subMesh], side.AddShared(a), side.AddShared(b), side.AddShared(c));
            return;
        }

        // Rotate the triangle so that "a" is alone on its side
        if (frontA == frontB) { int t = c; c = b; b = a; a = t; }
        else if (frontA == frontC) { int t = a; a = b; b = c; c = t; }

        Half single = distances[a] >= 0f ? front : back;
        Half pair = single == front ? back : front;
        Vector3 cutB = CutEdge(a, b, out Vector3 normalB);
        Vector3 cutC = CutEdge(a, c, out Vector3 normalC);

        AddTriangle(single.Triangles[subMesh], single.AddShared(a), single.Add(cutB, normalB), single.Add(cutC, normalC));

        int pairB = pair.AddShared(b);
        int pairCutC = pair.Add(cutC, normalC);
        AddTriangle(pair.Triangles[subMesh], pair.Add(cutB, normalB), pairB, pairCutC);
        AddTriangle(pair.Triangles[subMesh], pairB, pair.AddShared(c), pairCutC);

        if (cutB == cutC) return;
        // Keep the direction the same for both cases, so the cut lines form a chain around the hole
        cutStarts.Add(single == front ? cutB : cutC);
        cutEnds.Add(single == front ? cutC : cutB);
    }

    // Always calculated in the same vertex order, so neighbouring triangles get exactly the same point
    private static Vector3 CutEdge(int i, int j, out Vector3 normal)
    {
        Vector3 p = sourceVertices[i], q = sourceVertices[j];
        bool swap = p.x > q.x || (p.x == q.x && (p.y > q.y || (p.y == q.y && p.z > q.z)));
        if (swap)
        {
            (i, j) = (j, i);
            (p, q) = (q, p);
        }
        float t = distances[i] / (distances[i] - distances[j]);
        normal = Vector3.Lerp(sourceNormals[i], sourceNormals[j], t).normalized;
        return p + (q - p) * t;
    }

    private static void AddTriangle(List<int> triangles, int a, int b, int c)
    {
        triangles.Add(a);
        triangles.Add(b);
        triangles.Add(c);
    }

    // Follows the cut lines around every hole and fills it with a fan of triangles
    private static void CloseHoles(int capSubMesh, Vector3 planeNormal)
    {
        nextCut.Clear();
        for (int i = 0; i < cutStarts.Count; i++) nextCut[cutStarts[i]] = i;

        while (nextCut.Count > 0)
        {
            loop.Clear();
            Vector3 current = Vector3.zero;
            foreach (KeyValuePair<Vector3, int> entry in nextCut)
            {
                current = entry.Key;
                break;
            }
            while (nextCut.TryGetValue(current, out int index))
            {
                nextCut.Remove(current);
                loop.Add(current);
                current = cutEnds[index];
            }
            if (loop.Count >= 3) FillLoop(capSubMesh, planeNormal);
        }
    }

    private static void FillLoop(int capSubMesh, Vector3 planeNormal)
    {
        Vector3 centre = Vector3.zero;
        foreach (Vector3 point in loop) centre += point;
        centre /= loop.Count;

        // Which way round does the loop run, seen along the plane normal?
        Vector3 area = Vector3.zero;
        for (int i = 0; i < loop.Count; i++)
        {
            area += Vector3.Cross(loop[i] - centre, loop[(i + 1) % loop.Count] - centre);
        }
        bool alongNormal = Vector3.Dot(area, planeNormal) > 0f;
        AddFan(back, capSubMesh, centre, planeNormal, alongNormal);
        AddFan(front, capSubMesh, centre, -planeNormal, !alongNormal);
    }

    private static void AddFan(Half side, int capSubMesh, Vector3 centre, Vector3 normal, bool forward)
    {
        List<int> triangles = side.Triangles[capSubMesh];
        int middle = side.Add(centre, normal);
        int first = side.Vertices.Count;
        foreach (Vector3 point in loop) side.Add(point, normal);
        for (int i = 0; i < loop.Count; i++)
        {
            int a = first + i, b = first + (i + 1) % loop.Count;
            AddTriangle(triangles, middle, forward ? a : b, forward ? b : a);
        }
    }

    private static Vector3 Build(Half side, Mesh mesh, int subMeshCount)
    {
        Vector3 min = side.Vertices[0], max = side.Vertices[0];
        foreach (Vector3 vertex in side.Vertices)
        {
            min = Vector3.Min(min, vertex);
            max = Vector3.Max(max, vertex);
        }
        Vector3 centre = (min + max) * 0.5f;
        for (int i = 0; i < side.Vertices.Count; i++) side.Vertices[i] -= centre;

        mesh.Clear();
        mesh.SetVertices(side.Vertices);
        mesh.SetNormals(side.Normals);
        mesh.subMeshCount = subMeshCount;
        for (int i = 0; i < subMeshCount; i++) mesh.SetTriangles(side.Triangles[i], i);
        mesh.RecalculateBounds();
        return centre;
    }
}
