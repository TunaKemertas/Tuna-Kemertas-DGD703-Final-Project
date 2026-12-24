using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// One veggie on the order card: waiting, next (bounces) or done (tick).
public class RecipeSlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image highlight;
    [SerializeField] private Image tick;

    public void Show(Sprite veggie)
    {
        gameObject.SetActive(true);
        transform.DOKill(true);
        transform.localScale = Vector3.one;
        icon.sprite = veggie;
        icon.color = new Color(1f, 1f, 1f, 0.55f);
        highlight.enabled = false;
        tick.enabled = false;
    }

    public void SetNext()
    {
        icon.color = Color.white;
        highlight.enabled = true;
        transform.DOKill(true);
        transform.DOScale(1.14f, 0.4f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    public void SetDone()
    {
        highlight.enabled = false;
        tick.enabled = true;
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * 0.35f, 0.3f, 8, 0.8f).SetLink(gameObject);
    }

    public void Hide()
    {
        transform.DOKill();
        gameObject.SetActive(false);
    }
}
