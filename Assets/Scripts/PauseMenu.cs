using DG.Tweening;
using UnityEngine;

// Pause: opens with ESC or the pause button and stops the game.
[RequireComponent(typeof(CanvasGroup))]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private SettingsPanel settingsPanel;

    private CanvasGroup canvasGroup;
    private bool isPaused;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    // PauseMenu lives on a panel that starts hidden, so the ESC key is read by the PauseInput component on the HUD.
    public void TogglePause()
    {
        if (settingsPanel.IsOpen)
        {
            settingsPanel.Close();
            return;
        }
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (isPaused || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        isPaused = true;
        Time.timeScale = 0f;

        gameObject.SetActive(true);
        canvasGroup.interactable = true;
        canvasGroup.DOKill();
        window.DOKill();
        canvasGroup.alpha = 0f;
        window.anchoredPosition = new Vector2(0f, 300f);
        canvasGroup.DOFade(1f, 0.2f).SetUpdate(true).SetLink(gameObject);
        window.DOAnchorPos(Vector2.zero, 0.4f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        canvasGroup.interactable = false;
        canvasGroup.DOKill();
        window.DOKill();
        window.DOAnchorPos(new Vector2(0f, 300f), 0.2f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject);
        canvasGroup.DOFade(0f, 0.2f).SetUpdate(true).SetLink(gameObject).OnComplete(() =>
        {
            gameObject.SetActive(false);
            Time.timeScale = GameManager.Instance.GameSpeed;
        });
    }

    public void OpenSettings()
    {
        settingsPanel.Open();
    }
}
