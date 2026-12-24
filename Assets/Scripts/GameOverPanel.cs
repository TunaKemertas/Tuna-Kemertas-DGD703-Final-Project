using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Game Over / Win: shows the result and the score with an entrance animation.
[RequireComponent(typeof(CanvasGroup))]
public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text modeText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestText;
    [SerializeField] private Image resultIcon;
    [SerializeField] private Sprite winIcon;
    [SerializeField] private Sprite loseIcon;
    [SerializeField] private string[] modeNames;
    [SerializeField] private Color winColor = new Color(0.36f, 0.77f, 0.35f);
    [SerializeField] private Color loseColor = new Color(0.91f, 0.28f, 0.24f);

    public void Show(GameMode mode, bool timeUp, bool newBest, int score, int best)
    {
        bool win = timeUp || newBest;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        titleText.text = newBest ? "New Best!" : (timeUp ? "Time's Up!" : "Game Over");
        titleText.color = win ? winColor : loseColor;
        resultIcon.sprite = win ? winIcon : loseIcon;
        modeText.text = modeNames[(int)mode];
        bestText.text = "Best: " + best;
        scoreText.text = "Score: 0";

        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        window.localScale = Vector3.one * 0.3f;
        resultIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -180f);

        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(canvasGroup.DOFade(1f, 0.3f));
        sequence.Join(window.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
        sequence.Append(resultIcon.rectTransform.DORotate(Vector3.zero, 0.4f).SetEase(Ease.OutBack));
        sequence.Join(titleText.transform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 8, 0.8f));
        // Count the score up
        sequence.Append(DOVirtual.Int(0, score, 0.6f, value => scoreText.text = "Score: " + value));
        sequence.Append(scoreText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 8, 0.8f));
    }
}
