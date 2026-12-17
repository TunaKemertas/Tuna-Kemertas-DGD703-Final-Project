using DG.Tweening;
using UnityEngine;

// Juice: the title slowly grows and shrinks forever, like it is breathing.
public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.06f;
    [SerializeField] private float duration = 1.2f;

    private void Start()
    {
        transform.DOScale(transform.localScale * scaleAmount, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
