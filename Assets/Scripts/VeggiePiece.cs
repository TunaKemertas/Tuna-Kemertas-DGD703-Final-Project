using DG.Tweening;
using UnityEngine;

// One part of a sliced veggie. It flies away, shrinks and disappears.
// In the Main Menu and in Endless mode it can be sliced again while it is in the air.
[RequireComponent(typeof(Rigidbody), typeof(MeshFilter), typeof(MeshRenderer))]
public class VeggiePiece : MonoBehaviour, ISliceable
{
    [SerializeField] private int maxCuts = 3;
    [SerializeField] private float pushSpeed = 2.6f;
    [SerializeField] private float lifeTime = 1.15f;
    [SerializeField] private float cutDelay = 0.16f;
    [SerializeField] private ParticleSystem juicePrefab;

    private Rigidbody body;
    private MeshRenderer meshRenderer;
    private Mesh mesh;
    private int cutCount;
    private int capSubMesh;
    private Color juiceColor;
    private AudioClip sliceSound;
    private float readyTime;
    private bool active;

    public bool CanSlice => active && CanCutAgain && cutCount < maxCuts && Time.time >= readyTime;
    public bool CountsForCombo => false;
    public float Radius => mesh.bounds.extents.magnitude * transform.localScale.x * 0.55f;

    // There is no GameManager in the Main Menu
    private static bool CanCutAgain => GameManager.Instance == null || GameManager.Instance.PiecesCanBeSliced;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        mesh = new Mesh { name = "PieceMesh" };
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    private void OnEnable()
    {
        Blade.Targets.Add(this);
    }

    private void OnDisable()
    {
        active = false;
        Blade.Targets.Remove(this);
    }

    private void OnDestroy()
    {
        Destroy(mesh);
    }

    public void GetAxis(out Vector3 start, out Vector3 end)
    {
        start = end = transform.position;
    }

    // Cuts a mesh along the swipe and launches the two parts. Used by whole veggies and by pieces.
    public static void Split(VeggiePiece prefab, Transform source, Mesh sourceMesh, Material[] materials, int capSubMesh,
        Vector3 swipeStart, Vector3 swipeEnd, Vector3 velocity, int cutCount, Color juiceColor, AudioClip sliceSound)
    {
        // The cut plane contains the swipe line and looks away from the camera
        Vector3 direction = swipeEnd - swipeStart;
        direction.z = 0f;
        if (direction.sqrMagnitude < 0.000001f) direction = Vector3.right;
        Vector3 normal = Vector3.Cross(direction.normalized, Vector3.forward);

        // Keep the cut away from the very edge, so both parts are big enough to see
        Vector3 centre = source.TransformPoint(sourceMesh.bounds.center);
        float limit = sourceMesh.bounds.extents.magnitude * source.lossyScale.x * 0.3f;
        float offset = Mathf.Clamp(Vector3.Dot(swipeStart - centre, normal), -limit, limit);

        Vector3 localPoint = source.InverseTransformPoint(centre + normal * offset);
        Vector3 localNormal = source.InverseTransformDirection(normal).normalized;

        EffectPool pool = EffectPool.Instance;
        VeggiePiece front = pool.Get(prefab.gameObject, source.position, source.rotation).GetComponent<VeggiePiece>();
        VeggiePiece back = pool.Get(prefab.gameObject, source.position, source.rotation).GetComponent<VeggiePiece>();
        if (!MeshSlicer.Slice(sourceMesh, capSubMesh, localPoint, localNormal, front.mesh, back.mesh,
                out Vector3 frontOffset, out Vector3 backOffset))
        {
            pool.Release(front.gameObject);
            pool.Release(back.gameObject);
            return;
        }
        front.Launch(source, frontOffset, normal, materials, capSubMesh, velocity, cutCount, juiceColor, sliceSound);
        back.Launch(source, backOffset, -normal, materials, capSubMesh, velocity, cutCount, juiceColor, sliceSound);
    }

    private void Launch(Transform source, Vector3 offset, Vector3 away, Material[] materials, int cap,
        Vector3 velocity, int cuts, Color color, AudioClip sound)
    {
        transform.DOKill();
        transform.localScale = source.lossyScale;
        Vector3 position = source.TransformPoint(offset);
        transform.SetPositionAndRotation(position, source.rotation);
        body.position = position;
        body.rotation = source.rotation;
        meshRenderer.sharedMaterials = materials;
        cutCount = cuts;
        capSubMesh = cap;
        juiceColor = color;
        sliceSound = sound;
        readyTime = Time.time + cutDelay;
        active = true;

        body.linearVelocity = velocity * 0.6f + away * pushSpeed + Vector3.up * 1.2f;
        body.angularVelocity = new Vector3(Random.Range(-4f, 4f), Random.Range(-4f, 4f), -away.x * 5f);

        // Shrinks away quickly so it does not hide new veggies
        transform.DOScale(0f, 0.45f).SetDelay(lifeTime - 0.5f).SetEase(Ease.InBack).SetLink(gameObject);
        EffectPool.Instance.Release(gameObject, lifeTime);
    }

    public void Slice(Vector3 swipeStart, Vector3 swipeEnd)
    {
        if (!CanSlice) return;
        active = false;
        transform.DOKill();
        Split(EffectPool.Instance.PrefabOf(gameObject).GetComponent<VeggiePiece>(), transform, mesh,
            meshRenderer.sharedMaterials, capSubMesh, swipeStart, swipeEnd, body.linearVelocity, cutCount + 1, juiceColor, sliceSound);
        Veggie.SpawnJuice(juicePrefab, transform.position, juiceColor, 12);
        if (SoundManager.Instance != null) SoundManager.Instance.PlaySlice(sliceSound, 0.6f);
        if (GameManager.Instance != null) GameManager.Instance.OnPieceSliced();
        EffectPool.Instance.Release(gameObject);
    }
}
