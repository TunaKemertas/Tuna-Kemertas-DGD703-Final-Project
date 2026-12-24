using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

// A big 3D veggie floating in the Main Menu. Slice it like in the game: the eggplant starts the game.
public class MenuVeggie : MonoBehaviour, ISliceable
{
    [SerializeField] private Camera menuCamera;
    [SerializeField] private Vector2 viewportPosition = new Vector2(0.2f, 0.42f);
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float spinSpeed = 45f;
    [SerializeField] private MeshFilter model;
    [SerializeField] private Material fleshMaterial;
    [SerializeField] private Color juiceColor = Color.white;
    [SerializeField] private VeggiePiece piecePrefab;
    [SerializeField] private ParticleSystem juicePrefab;
    [SerializeField] private PopupPanel[] blockingPanels;
    [SerializeField] private UnityEvent onSliced = new UnityEvent();

    private Vector3 startScale;
    private float angle;
    private bool sliced;

    public bool CountsForCombo => false;
    public float Radius => radius * transform.lossyScale.x;

    public bool CanSlice
    {
        get
        {
            if (sliced) return false;
            foreach (PopupPanel panel in blockingPanels)
            {
                if (panel.IsOpen) return false;
            }
            return true;
        }
    }

    private void Awake()
    {
        startScale = transform.localScale;
    }

    private void OnEnable()
    {
        Blade.Targets.Add(this);
        Appear();
    }

    private void OnDisable()
    {
        Blade.Targets.Remove(this);
    }

    private void Appear()
    {
        sliced = false;
        model.gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
        transform.DOScale(startScale, 0.5f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    private void Update()
    {
        // Stays at the same place on every screen size, floats up and down and spins
        Vector3 point = new Vector3(viewportPosition.x, viewportPosition.y, -menuCamera.transform.position.z);
        transform.position = menuCamera.ViewportToWorldPoint(point) + Vector3.up * (Mathf.Sin(Time.time * 1.8f) * 0.15f);
        angle += spinSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(12f, 0f, -14f) * Quaternion.Euler(0f, angle, 0f);
    }

    public void GetAxis(out Vector3 start, out Vector3 end)
    {
        Vector3 half = transform.up * (0.35f * transform.lossyScale.x);
        start = transform.position - half;
        end = transform.position + half;
    }

    public void Slice(Vector3 swipeStart, Vector3 swipeEnd)
    {
        if (!CanSlice) return;
        sliced = true;
        Material[] whole = model.GetComponent<MeshRenderer>().sharedMaterials;
        Material[] materials = new Material[whole.Length + 1];
        whole.CopyTo(materials, 0);
        materials[whole.Length] = fleshMaterial;

        VeggiePiece.Split(piecePrefab, model.transform, model.sharedMesh, materials, whole.Length,
            swipeStart, swipeEnd, Vector3.up * 3f, 0, juiceColor);
        Veggie.SpawnJuice(juicePrefab, transform.position, juiceColor, 40);
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySlice(1f);
            SoundManager.Instance.PlaySplat();
        }
        model.gameObject.SetActive(false);
        onSliced.Invoke();
        DOVirtual.DelayedCall(1.5f, Appear).SetLink(gameObject);
    }
}
