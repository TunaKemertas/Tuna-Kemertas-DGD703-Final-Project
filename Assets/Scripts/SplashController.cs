using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Splash: logo animates in, the loading bar fills, a "done" punch, then fade to the Main Menu.
public class SplashController : MonoBehaviour
{
    [SerializeField] private RectTransform logo;
    [SerializeField] private Image logoImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fillDuration = 2.5f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        logo.localScale = Vector3.zero;
        logoImage.color = new Color(1f, 1f, 1f, 0f);
        titleText.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
        loadingText.text = "Loading 0%";

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        // 1. Logo pops in and fades in
        sequence.Append(logo.DOScale(1f, 0.7f).SetEase(Ease.OutBack));
        sequence.Join(logoImage.DOFade(1f, 0.5f));
        sequence.Join(logo.DORotate(new Vector3(0f, 0f, 360f), 0.7f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic));
        sequence.Append(titleText.DOFade(1f, 0.4f));
        // 2. Loading bar fills
        sequence.Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad)
            .OnUpdate(() => loadingText.text = "Loading " + Mathf.RoundToInt(loadingBarFill.fillAmount * 100f) + "%"));
        // 3. "Done" animation
        sequence.AppendCallback(OnLoadingDone);
        sequence.Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.4f, 8, 0.8f));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.2f, 0.4f, 8, 0.8f));
        sequence.AppendInterval(0.3f);
        // 4. Fade out and open the Main Menu
        sequence.Append(fadeOverlay.DOFade(1f, 0.5f));
        sequence.OnComplete(() => SceneManager.LoadScene(nextSceneName));
    }

    private void OnLoadingDone()
    {
        loadingText.text = "Ready!";
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayLoadDone();
        }
    }
}
