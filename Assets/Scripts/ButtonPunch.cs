using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Juice: the button punches (scales up and wobbles back) when clicked.
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchAmount = 0.15f;
    [SerializeField] private float duration = 0.3f;

    private Vector3 startScale;

    private void Awake()
    {
        startScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    private void Punch()
    {
        transform.DOKill(true);
        transform.localScale = startScale;
        transform.DOPunchScale(Vector3.one * punchAmount, duration, 8, 0.8f)
            .SetUpdate(true)
            .SetLink(gameObject);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayClick();
        }
    }
}
