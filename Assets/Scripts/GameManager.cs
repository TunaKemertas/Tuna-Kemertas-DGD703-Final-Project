using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs one round: score, time, lives, win and lose.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private HUDController hud;
    [SerializeField] private VeggieSpawner spawner;
    [SerializeField] private Blade blade;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private Transform cameraTransform;

    [Header("Rules")]
    [SerializeField] private float timeLimit = 60f;
    [SerializeField] private int targetScore = 40;
    [SerializeField] private int startLives = 3;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private const string BestScoreKey = "BestScore";

    private readonly List<Veggie> activeVeggies = new List<Veggie>();
    private int score;
    private int lives;
    private float timeLeft;

    public bool IsPlaying { get; private set; }
    public IReadOnlyList<Veggie> ActiveVeggies => activeVeggies;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        score = 0;
        lives = startLives;
        timeLeft = timeLimit;
        hud.Init(score, targetScore, lives, timeLeft);
        IsPlaying = true;
        spawner.StartSpawning();
    }

    private void Update()
    {
        if (!IsPlaying) return;

        timeLeft -= Time.deltaTime;
        hud.SetTime(Mathf.Max(timeLeft, 0f));
        if (timeLeft <= 0f)
        {
            EndGame(score >= targetScore);
        }
    }

    public void Register(Veggie veggie) { activeVeggies.Add(veggie); }
    public void Unregister(Veggie veggie) { activeVeggies.Remove(veggie); }

    public void OnVeggieSliced()
    {
        if (!IsPlaying) return;
        AddScore(1);
    }

    public void OnCombo(int count)
    {
        if (!IsPlaying) return;
        hud.ShowCombo(count);
        AddScore(count);
    }

    public void OnVeggieMissed()
    {
        if (!IsPlaying) return;
        lives--;
        hud.LoseLife(lives);
        ShakeCamera(0.25f);
        if (lives <= 0)
        {
            EndGame(false);
        }
    }

    public void OnBombSliced()
    {
        if (!IsPlaying) return;
        ShakeCamera(0.8f);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayBomb();
        EndGame(false);
    }

    private void AddScore(int amount)
    {
        score += amount;
        hud.SetScore(score);
        if (score >= targetScore)
        {
            EndGame(true);
        }
    }

    private void EndGame(bool win)
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        spawner.StopSpawning();
        blade.enabled = false;

        int best = PlayerPrefs.GetInt(BestScoreKey, 0);
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt(BestScoreKey, best);
        }

        int finalScore = score;
        int finalBest = best;
        DOVirtual.DelayedCall(0.8f, () =>
        {
            gameOverPanel.Show(win, finalScore, finalBest);
            if (SoundManager.Instance != null)
            {
                if (win) SoundManager.Instance.PlayWin();
                else SoundManager.Instance.PlayLose();
            }
        }).SetLink(gameObject);
    }

    public void ShakeCamera(float strength)
    {
        cameraTransform.DOComplete();
        cameraTransform.DOShakePosition(0.35f, strength, 20, 90f).SetLink(cameraTransform.gameObject);
    }

    // Wired to the Restart buttons in the Inspector
    public void Restart()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Wired to the Main Menu buttons in the Inspector
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
