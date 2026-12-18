using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Shows score, time and lives during the game, with a small juice effect when a value changes.
public class HUDController : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [FormerlySerializedAs("targetText")]
    [SerializeField] private TMP_Text bestText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Color normalTimeColor = Color.white;
    [SerializeField] private Color warningTimeColor = new Color(0.91f, 0.28f, 0.24f);

    private int lastShownSecond = -1;

    public void Init(int score, int best, int lives, float time)
    {
        // Make sure every character we show is already in the font atlas (no hitch on the first score)
        PrepareFont(scoreText, "0123456789");
        PrepareFont(comboText, "0123456789 INONESWIPE!+BU");

        scoreText.text = score.ToString();
        bestText.text = "Best: " + best;
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < lives ? heartFull : heartEmpty;
        }
        SetTime(time);
        comboText.gameObject.SetActive(false);

        // Hint fades out after a moment (playtest fix: explains combos and bombs)
        hintText.text = "Swipe to slice! 3+ veggies in one swipe = COMBO\nBombs cost a life";
        hintText.alpha = 1f;
        hintText.DOFade(0f, 0.6f).SetDelay(3.5f).SetLink(hintText.gameObject);
        hintText.transform.DOScale(1.1f, 0.6f).SetLoops(4, LoopType.Yoyo).SetEase(Ease.InOutSine)
            .SetLink(hintText.gameObject);
    }

    private static void PrepareFont(TMP_Text text, string characters)
    {
        if (text.font != null)
        {
            text.font.TryAddCharacters(characters);
        }
    }

    public void SetScore(int score)
    {
        scoreText.text = score.ToString();
        scoreText.transform.DOComplete();
        scoreText.transform.DOPunchScale(Vector3.one * 0.35f, 0.3f, 8, 0.8f).SetLink(scoreText.gameObject);
    }

    public void SetTime(float time)
    {
        int seconds = Mathf.CeilToInt(time);
        if (seconds == lastShownSecond) return;
        lastShownSecond = seconds;
        timeText.text = seconds.ToString();

        if (seconds <= 10)
        {
            timeText.color = warningTimeColor;
            timeText.transform.DOComplete();
            timeText.transform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.6f).SetLink(timeText.gameObject);
        }
        else
        {
            timeText.color = normalTimeColor;
        }
    }

    public void LoseLife(int livesLeft)
    {
        int index = Mathf.Clamp(livesLeft, 0, hearts.Length - 1);
        Image heart = hearts[index];
        heart.sprite = heartEmpty;
        RectTransform heartRect = heart.rectTransform;
        heartRect.DOComplete();
        heartRect.DOPunchScale(Vector3.one * 0.5f, 0.4f, 8, 0.8f).SetLink(heart.gameObject);
        heartRect.DOShakeAnchorPos(0.4f, 18f, 30).SetLink(heart.gameObject);
    }

    public void ShowCombo(int count)
    {
        comboText.gameObject.SetActive(true);
        comboText.enableAutoSizing = true;
        comboText.fontSizeMin = 50f;
        comboText.fontSizeMax = 100f;
        comboText.text = count + " IN ONE SWIPE! +" + count + " BONUS";
        comboText.DOKill();
        comboText.transform.DOKill();
        comboText.alpha = 1f;
        comboText.transform.localScale = Vector3.zero;
        comboText.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-8f, 8f));
        comboText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(comboText.gameObject);
        comboText.DOFade(0f, 0.4f).SetDelay(0.9f).SetLink(comboText.gameObject)
            .OnComplete(() => comboText.gameObject.SetActive(false));
    }
}
