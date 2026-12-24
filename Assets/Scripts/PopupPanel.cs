using DG.Tweening;
using UnityEngine;

// A window on a dark overlay that pops in and out. Base of the Settings and Mode Select panels.
[RequireComponent(typeof(CanvasGroup))]
public class PopupPanel : MonoBehaviour
{
    [SerializeField] private RectTransform window;

    private CanvasGroup canvasGroup;

    public bool IsOpen => gameObject.activeSelf;

    public virtual void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.interactable = true;

        canvasGroup.DOKill();
        window.DOKill();
        canvasGroup.alpha = 0f;
        window.localScale = Vector3.one * 0.6f;
        canvasGroup.DOFade(1f, 0.25f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Close()
    {
        canvasGroup.interactable = false;
        canvasGroup.DOKill();
        window.DOKill();
        // Closing is faster than opening
        window.DOScale(0.8f, 0.15f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject);
        canvasGroup.DOFade(0f, 0.15f).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() => gameObject.SetActive(false));
    }
}
