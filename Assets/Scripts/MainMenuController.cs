using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Starts a game from the Main Menu. The buttons are wired up in the Inspector (OnClick).
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private Image fadeOverlay;

    private bool leaving;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    public void StartGame(GameMode mode)
    {
        GameSession.Mode = mode;
        StartLastMode();
    }

    // Used by the big eggplant: slicing it starts the mode that was played last
    public void StartLastMode()
    {
        if (leaving) return;
        leaving = true;
        fadeOverlay.raycastTarget = true;
        fadeOverlay.transform.SetAsLastSibling();
        fadeOverlay.DOFade(1f, 0.35f).SetDelay(0.25f).SetLink(gameObject)
            .OnComplete(() => SceneManager.LoadScene(gameSceneName));
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
