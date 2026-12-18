using DG.Tweening;
using UnityEngine;

// A flying veggie (or bomb). When the blade hits it, it splits into two halves and splashes juice.
[RequireComponent(typeof(Rigidbody))]
public class Veggie : MonoBehaviour
{
    [SerializeField] private bool isBomb;
    [SerializeField] private float radius = 0.55f;
    [SerializeField] private GameObject halfLeftPrefab;
    [SerializeField] private GameObject halfRightPrefab;
    [SerializeField] private Color juiceColor = Color.red;
    [SerializeField] private ParticleSystem juicePrefab;
    [SerializeField] private SpriteRenderer splatPrefab;
    [SerializeField] private float splatDepth = 4f;

    private Rigidbody body;
    private float killY = -10f;

    public bool IsBomb => isBomb;
    public bool IsSliced { get; private set; }
    public float Radius => radius * transform.lossyScale.x;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.Unregister(this);
    }

    public void Launch(Vector3 velocity, Vector3 spin, float bottomY)
    {
        IsSliced = false;
        killY = bottomY;
        body.linearVelocity = velocity;
        body.angularVelocity = spin;
    }

    private void Update()
    {
        if (transform.position.y < killY && body.linearVelocity.y < 0f)
        {
            if (!isBomb && !IsSliced && GameManager.Instance != null)
            {
                GameManager.Instance.OnVeggieMissed();
            }
            EffectPool.Instance.Release(gameObject);
        }
    }

    // Prepares the effects of this veggie before the game starts
    public void PrewarmEffects(int count)
    {
        EffectPool pool = EffectPool.Instance;
        pool.Prewarm(gameObject, count);
        if (halfLeftPrefab != null) pool.Prewarm(halfLeftPrefab, count);
        if (halfRightPrefab != null) pool.Prewarm(halfRightPrefab, count);
        pool.Prewarm(juicePrefab.gameObject, count);
        pool.Prewarm(splatPrefab.gameObject, count);
    }

    public void Slice(Vector3 bladeDirection)
    {
        if (IsSliced) return;
        IsSliced = true;
        Vector3 position = transform.position;

        SpawnJuice(position);

        if (isBomb)
        {
            GameManager.Instance.OnBombSliced();
            EffectPool.Instance.Release(gameObject);
            return;
        }

        // Rotate the halves so the cut follows the swipe direction
        Quaternion cutRotation = Quaternion.LookRotation(Vector3.forward, bladeDirection) * Quaternion.Euler(0f, 0f, 0f);
        SpawnHalf(halfLeftPrefab, position, cutRotation);
        SpawnHalf(halfRightPrefab, position, cutRotation);
        SpawnSplat(position);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySlice();
            SoundManager.Instance.PlaySplat();
        }
        GameManager.Instance.OnVeggieSliced();
        EffectPool.Instance.Release(gameObject);
    }

    private void SpawnHalf(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject half = EffectPool.Instance.Get(prefab, position, rotation);
        half.transform.localScale = transform.lossyScale;

        // Push the half away from the cut
        Renderer halfRenderer = half.GetComponentInChildren<Renderer>();
        Vector3 away = halfRenderer.bounds.center - position;
        away.z = 0f;
        if (away.sqrMagnitude < 0.0001f) away = Random.insideUnitCircle;
        away.Normalize();

        Rigidbody halfBody = half.GetComponent<Rigidbody>();
        halfBody.linearVelocity = body.linearVelocity * 0.6f + away * 3f + Vector3.up * 1.5f;
        halfBody.angularVelocity = new Vector3(Random.Range(-6f, 6f), Random.Range(-6f, 6f), away.x * -8f);
        EffectPool.Instance.Release(half, 3f);
    }

    private void SpawnJuice(Vector3 position)
    {
        GameObject juiceObject = EffectPool.Instance.Get(juicePrefab.gameObject, position, Quaternion.identity);
        ParticleSystem juice = juiceObject.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = juice.main;
        main.stopAction = ParticleSystemStopAction.None;
        main.startColor = juiceColor;
        juice.Clear();
        juice.Play();
        EffectPool.Instance.Release(juiceObject, 1.2f);
    }

    private void SpawnSplat(Vector3 position)
    {
        GameObject splatObject = EffectPool.Instance.Get(splatPrefab.gameObject,
            new Vector3(position.x, position.y, splatDepth), Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
        SpriteRenderer splat = splatObject.GetComponent<SpriteRenderer>();
        splat.DOKill();
        splat.transform.DOKill();
        Color color = juiceColor;
        color.a = 0.75f;
        splat.color = color;
        Vector3 targetScale = splatPrefab.transform.localScale * Random.Range(0.8f, 1.3f);
        splat.transform.localScale = targetScale * 0.3f;
        splat.transform.DOScale(targetScale, 0.15f).SetEase(Ease.OutBack).SetLink(splat.gameObject);
        splat.DOFade(0f, 1.2f).SetDelay(1.2f).SetLink(splat.gameObject)
            .OnComplete(() => EffectPool.Instance.Release(splatObject));
    }
}
