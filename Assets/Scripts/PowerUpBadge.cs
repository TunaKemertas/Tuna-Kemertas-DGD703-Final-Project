using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Shows an active power-up on the HUD: icon plus a ring that empties while the time runs out.
public class PowerUpBadge : MonoBehaviour
{
    [SerializeField] private Image ring;

    public void Show()
    {
        gameObject.SetActive(true);
        transform.DOKill();
        transform.localScale = Vector3.zero;
        transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    // amount: 1 = just started, 0 = over
    public void SetAmount(float amount)
    {
        ring.fillAmount = amount;
    }

    public void Hide()
    {
        transform.DOKill();
        transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() => gameObject.SetActive(false));
    }
}
