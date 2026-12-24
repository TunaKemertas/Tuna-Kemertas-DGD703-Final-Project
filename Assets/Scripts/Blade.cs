using System.Collections.Generic;
using UnityEngine;

// Follows the finger / mouse. Fast swipes slice everything they pass through.
public class Blade : MonoBehaviour
{
    // Everything that can be sliced right now adds itself to this list
    public static readonly List<ISliceable> Targets = new List<ISliceable>();

    // The veggies fly at z = 0, the trail is drawn a little in front of them
    private const float TrailDepth = -1.5f;

    [SerializeField] private Camera gameCamera;
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private float minSliceSpeed = 5f;
    [SerializeField] private float bladeRadius = 0.12f;
    [SerializeField] private float comboWindow = 0.35f;

    private readonly List<ISliceable> hitBuffer = new List<ISliceable>();
    private Vector3 lastPosition;
    private bool swiping;
    private int comboCount;
    private float comboTimer;

    private void OnDisable()
    {
        EndSwipe();
        comboCount = 0;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            EndSwipe();
            return;
        }

        if (Input.GetMouseButtonDown(0)) BeginSwipe(Input.mousePosition);
        else if (Input.GetMouseButtonUp(0)) EndSwipe();
        else if (Input.GetMouseButton(0)) MoveSwipe(Input.mousePosition);

        UpdateCombo();
    }

    public void BeginSwipe(Vector2 screenPosition)
    {
        lastPosition = ScreenToWorld(screenPosition, 0f);
        transform.position = ScreenToWorld(screenPosition, TrailDepth);
        trail.Clear();
        trail.emitting = true;
        swiping = true;
    }

    public void MoveSwipe(Vector2 screenPosition)
    {
        if (!swiping) return;
        Vector3 position = ScreenToWorld(screenPosition, 0f);
        transform.position = ScreenToWorld(screenPosition, TrailDepth);

        float speed = (position - lastPosition).magnitude / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        if (speed >= minSliceSpeed)
        {
            hitBuffer.Clear();
            hitBuffer.AddRange(Targets);
            foreach (ISliceable target in hitBuffer)
            {
                if (!target.CanSlice) continue;
                target.GetAxis(out Vector3 start, out Vector3 end);
                if (SegmentDistance(lastPosition, position, start, end) > target.Radius + bladeRadius) continue;

                if (target.CountsForCombo)
                {
                    comboCount++;
                    comboTimer = comboWindow;
                }
                target.Slice(lastPosition, position);
            }
        }
        lastPosition = position;
    }

    public void EndSwipe()
    {
        if (!swiping) return;
        swiping = false;
        trail.emitting = false;
    }

    // Veggies sliced within a short time of each other belong to the same combo
    private void UpdateCombo()
    {
        if (comboCount == 0) return;
        comboTimer -= Time.unscaledDeltaTime;
        if (comboTimer > 0f) return;
        if (comboCount >= 3 && GameManager.Instance != null) GameManager.Instance.OnCombo(comboCount);
        comboCount = 0;
    }

    private Vector3 ScreenToWorld(Vector2 screenPosition, float depth)
    {
        Ray ray = gameCamera.ScreenPointToRay(screenPosition);
        new Plane(Vector3.forward, new Vector3(0f, 0f, depth)).Raycast(ray, out float enter);
        return ray.GetPoint(enter);
    }

    // Shortest distance between two line segments in the screen plane (x, y)
    private static float SegmentDistance(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        if (Cross(b - a, c - a) * Cross(b - a, d - a) < 0f && Cross(d - c, a - c) * Cross(d - c, b - c) < 0f) return 0f;
        return Mathf.Min(
            Mathf.Min(PointDistance(a, c, d), PointDistance(b, c, d)),
            Mathf.Min(PointDistance(c, a, b), PointDistance(d, a, b)));
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.x * b.y - a.y * b.x;
    }

    private static float PointDistance(Vector2 point, Vector2 start, Vector2 end)
    {
        Vector2 segment = end - start;
        float lengthSquared = segment.sqrMagnitude;
        if (lengthSquared < 0.000001f) return Vector2.Distance(point, start);
        float t = Mathf.Clamp01(Vector2.Dot(point - start, segment) / lengthSquared);
        return Vector2.Distance(point, start + segment * t);
    }
}
