using DG.Tweening;
using UnityEngine;

// A pulsing glow behind bombs (red ring = danger) and power-ups, so they stand out between the veggies.
public class GlowPulse : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.2f;
    [SerializeField] private float duration = 0.35f;

    // How far the glow sits behind the item
    private const float Depth = 1.2f;

    private Vector3 startScale;
    private Transform view;

    private void Awake()
    {
        startScale = transform.localScale;
        view = Camera.main.transform;
    }

    private void OnEnable()
    {
        transform.localScale = startScale;
        transform.DOScale(startScale * scaleAmount, duration).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    private void OnDisable()
    {
        transform.DOKill();
    }

    private void LateUpdate()
    {
        // The parent spins, the glow always faces the camera and stays exactly behind it as seen by the camera
        Vector3 item = transform.parent.position;
        Vector3 ray = item - view.position;
        transform.SetPositionAndRotation(item + ray * (Depth / ray.z), Quaternion.identity);
    }
}
