using DG.Tweening;
using UnityEngine;

// A flying veggie, bomb or power-up. Veggies split along the swipe and splash juice.
[RequireComponent(typeof(Rigidbody))]
public class Veggie : MonoBehaviour, ISliceable
{
    [SerializeField] private ItemKind kind = ItemKind.Veggie;
    [SerializeField] private Sprite icon;
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float halfLength;
    [SerializeField] private Color juiceColor = Color.red;
    [SerializeField] private Material fleshMaterial;
    [SerializeField] private MeshFilter model;
    [SerializeField] private VeggiePiece piecePrefab;
    [SerializeField] private ParticleSystem juicePrefab;
    [SerializeField] private SpriteRenderer splatPrefab;
    [SerializeField] private SpriteRenderer slashPrefab;
    [SerializeField] private float splatDepth = 4f;

    private Rigidbody body;
    private Material[] pieceMaterials;
    private float killY = -100f;
    private bool sliced;

    public ItemKind Kind => kind;
    public Sprite Icon => icon;
    public bool CanSlice => !sliced;
    public bool CountsForCombo => kind == ItemKind.Veggie;
    public float Radius => radius * transform.lossyScale.x;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (kind != ItemKind.Veggie) return;

        // Pieces use the same materials plus one extra slot for the cut face
        Material[] whole = model.GetComponent<MeshRenderer>().sharedMaterials;
        pieceMaterials = new Material[whole.Length + 1];
        whole.CopyTo(pieceMaterials, 0);
        pieceMaterials[whole.Length] = fleshMaterial;
    }

    private void OnEnable()
    {
        sliced = false;
        Blade.Targets.Add(this);
    }

    private void OnDisable()
    {
        Blade.Targets.Remove(this);
    }

    public void GetAxis(out Vector3 start, out Vector3 end)
    {
        Vector3 half = transform.up * (halfLength * transform.lossyScale.x);
        start = transform.position - half;
        end = transform.position + half;
    }

    public void Launch(Vector3 velocity, Vector3 spin, float bottomY)
    {
        killY = bottomY;
        body.linearVelocity = velocity;
        body.angularVelocity = spin;
    }

    private void Update()
    {
        if (transform.position.y >= killY || body.linearVelocity.y >= 0f) return;
        if (kind == ItemKind.Veggie && GameManager.Instance != null) GameManager.Instance.OnVeggieMissed(this);
        EffectPool.Instance.Release(gameObject);
    }

    // Creates the effects of this veggie before the game starts, so the first slice is smooth
    public void PrewarmEffects()
    {
        EffectPool pool = EffectPool.Instance;
        pool.Prewarm(gameObject, 2);
        if (piecePrefab != null) pool.Prewarm(piecePrefab.gameObject, 2);
        pool.Prewarm(juicePrefab.gameObject, 1);
        if (splatPrefab != null) pool.Prewarm(splatPrefab.gameObject, 2);
        if (slashPrefab != null) pool.Prewarm(slashPrefab.gameObject, 1);
    }

    public void Slice(Vector3 swipeStart, Vector3 swipeEnd)
    {
        if (sliced) return;
        sliced = true;
        Vector3 position = transform.position;

        if (kind == ItemKind.Veggie)
        {
            VeggiePiece.Split(piecePrefab, model.transform, model.sharedMesh, pieceMaterials, pieceMaterials.Length - 1,
                swipeStart, swipeEnd, body.linearVelocity, 0, juiceColor);
            SpawnSplat(position);
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySlice(1f);
                SoundManager.Instance.PlaySplat();
            }
        }
        SpawnSlash(position, swipeEnd - swipeStart);
        SpawnJuice(juicePrefab, position, juiceColor, 30);

        if (GameManager.Instance != null) GameManager.Instance.OnItemSliced(this);
        EffectPool.Instance.Release(gameObject);
    }

    public static void SpawnJuice(ParticleSystem prefab, Vector3 position, Color color, int count)
    {
        GameObject juiceObject = EffectPool.Instance.Get(prefab.gameObject, position, Quaternion.identity);
        ParticleSystem juice = juiceObject.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = juice.main;
        main.startColor = color;
        juice.Clear();
        juice.Emit(count);
        EffectPool.Instance.Release(juiceObject, 1.2f);
    }

    // The juice stain on the wall behind the veggies
    private void SpawnSplat(Vector3 position)
    {
        GameObject splatObject = EffectPool.Instance.Get(splatPrefab.gameObject,
            new Vector3(position.x, position.y, splatDepth), Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
        SpriteRenderer splat = splatObject.GetComponent<SpriteRenderer>();
        splat.DOKill();
        splat.transform.DOKill();
        Color color = juiceColor;
        color.a = 0.7f;
        splat.color = color;
        Vector3 targetScale = splatPrefab.transform.localScale * Random.Range(1f, 1.6f);
        splat.transform.localScale = targetScale * 0.3f;
        splat.transform.DOScale(targetScale, 0.15f).SetEase(Ease.OutBack).SetLink(splatObject);
        splat.DOFade(0f, 1.5f).SetDelay(2f).SetLink(splatObject)
            .OnComplete(() => EffectPool.Instance.Release(splatObject));
    }

    // A short white flash along the cut
    private void SpawnSlash(Vector3 position, Vector3 direction)
    {
        if (slashPrefab == null) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject slashObject = EffectPool.Instance.Get(slashPrefab.gameObject,
            new Vector3(position.x, position.y, -1.5f), Quaternion.Euler(0f, 0f, angle));
        SpriteRenderer slash = slashObject.GetComponent<SpriteRenderer>();
        slash.DOKill();
        slash.transform.DOKill();
        slash.color = Color.white;
        Vector3 fullScale = slashPrefab.transform.localScale;
        slash.transform.localScale = new Vector3(fullScale.x * 0.4f, fullScale.y, 1f);
        slash.transform.DOScale(new Vector3(fullScale.x, fullScale.y * 0.2f, 1f), 0.2f).SetEase(Ease.OutCubic).SetLink(slashObject);
        slash.DOFade(0f, 0.2f).SetEase(Ease.InQuad).SetLink(slashObject)
            .OnComplete(() => EffectPool.Instance.Release(slashObject));
    }
}
