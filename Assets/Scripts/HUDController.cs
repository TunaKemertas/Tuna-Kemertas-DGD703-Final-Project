using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows score, time and lives during the game, with a small juice effect when a value changes.
public class HUDController : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Image flashOverlay;
    [SerializeField] private Color normalTimeColor = Color.white;
    [SerializeField] private Color warningTimeColor = new Color(0.91f, 0.28f, 0.24f);
    [SerializeField, TextArea] private string[] modeHints;

    private int lastShownSecond = -1;

    public void Init(GameMode mode, int best, int lives, float time)
    {
        scoreText.text = "0";
        bestText.text = "Best: " + best;
        for (int i = 0; i < hearts.Length; i++) hearts[i].sprite = i < lives ? heartFull : heartEmpty;
        SetTime(time, mode != GameMode.Endless);
        bannerText.gameObject.SetActive(false);

        // The hint explains the mode and fades out after a moment
        hintText.text = modeHints[(int)mode];
        hintText.alpha = 1f;
        hintText.DOFade(0f, 0.6f).SetDelay(4f).SetLink(hintText.gameObject);
        hintText.transform.DOScale(1.06f, 0.6f).SetLoops(6, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(hintText.gameObject);
    }

    public void SetScore(int score)
    {
        scoreText.text = score.ToString();
        scoreText.transform.DOComplete();
        scoreText.transform.DOPunchScale(Vector3.one * 0.35f, 0.3f, 8, 0.8f).SetLink(scoreText.gameObject);
    }

    public void SetTime(float time, bool countsDown)
    {
        int seconds = countsDown ? Mathf.CeilToInt(time) : Mathf.FloorToInt(time);
        if (seconds == lastShownSecond) return;
        lastShownSecond = seconds;
        timeText.text = seconds.ToString();

        bool warning = countsDown && seconds <= 10;
        timeText.color = warning ? warningTimeColor : normalTimeColor;
        if (!warning) return;
        timeText.transform.DOComplete();
        timeText.transform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.6f).SetLink(timeText.gameObject);
    }

    public void LoseLife(int index)
    {
        Image heart = hearts[Mathf.Clamp(index, 0, hearts.Length - 1)];
        heart.sprite = heartEmpty;
        RectTransform heartRect = heart.rectTransform;
        heartRect.DOComplete();
        heartRect.DOPunchScale(Vector3.one * 0.5f, 0.4f, 8, 0.8f).SetLink(heart.gameObject);
        heartRect.DOShakeAnchorPos(0.4f, 18f, 30).SetLink(heart.gameObject);
    }

    public void GainLife(int index)
    {
        Image heart = hearts[index];
        heart.sprite = heartFull;
        heart.rectTransform.DOComplete();
        heart.rectTransform.localScale = Vector3.zero;
        heart.rectTransform.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetLink(heart.gameObject);
    }

    // Big message in the middle: combos, power-ups and finished dishes
    public void ShowBanner(string message)
    {
        bannerText.gameObject.SetActive(true);
        bannerText.text = message;
        bannerText.DOKill();
        bannerText.transform.DOKill();
        bannerText.alpha = 1f;
        bannerText.transform.localScale = Vector3.zero;
        bannerText.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-6f, 6f));
        bannerText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(bannerText.gameObject);
        bannerText.DOFade(0f, 0.4f).SetDelay(0.9f).SetLink(bannerText.gameObject)
            .OnComplete(() => bannerText.gameObject.SetActive(false));
    }

    // White flash when a bomb explodes
    public void Flash()
    {
        flashOverlay.DOKill();
        flashOverlay.color = new Color(1f, 1f, 1f, 0.8f);
        flashOverlay.DOFade(0f, 0.45f).SetEase(Ease.OutQuad).SetLink(flashOverlay.gameObject);
    }
}
