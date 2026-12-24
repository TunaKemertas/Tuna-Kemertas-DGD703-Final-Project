using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs one round in the chosen mode: score, time, lives, combos and the end of the game.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private HUDController hud;
    [SerializeField] private VeggieSpawner spawner;
    [SerializeField] private Blade blade;
    [SerializeField] private PowerUpController powerUps;
    [SerializeField] private RecipeOrder recipeOrder;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private Transform cameraTransform;

    [Header("Rules")]
    [SerializeField] private float timeLimit = 60f;
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float recipeBonusTime = 6f;
    [SerializeField] private int recipeBonusPoints = 5;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private GameMode mode;
    private int score;
    private int lives;
    private int dishesServed;
    private float time;

    public bool IsPlaying { get; private set; }

    // Only in Endless mode the flying pieces can be sliced again
    public bool PiecesCanBeSliced => mode == GameMode.Endless;

    // The pause menu goes back to this speed (the Ice power-up slows the game down)
    public float GameSpeed => powerUps.GameSpeed;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;
        // Room for many tweens at once (splats, pieces, punches), so DOTween never has to grow during play
        DOTween.SetTweensCapacity(500, 100);
    }

    private void Start()
    {
        mode = GameSession.Mode;
        lives = maxLives;
        time = mode == GameMode.Endless ? 0f : timeLimit;
        hud.Init(mode, GameSession.GetBest(mode), lives, time);
        spawner.StartSpawning(mode);
        if (mode == GameMode.Recipe) NextOrder();
        IsPlaying = true;
    }

    private void Update()
    {
        if (!IsPlaying) return;

        // Endless counts up, the other modes count down
        if (mode == GameMode.Endless)
        {
            time += Time.deltaTime;
            hud.SetTime(time, false);
            return;
        }
        time -= Time.deltaTime;
        hud.SetTime(Mathf.Max(time, 0f), true);
        if (time <= 0f) EndGame(true);
    }

    public void OnItemSliced(Veggie item)
    {
        if (!IsPlaying) return;
        switch (item.Kind)
        {
            case ItemKind.Bomb:
                ShakeCamera(0.8f);
                hud.Flash();
                if (SoundManager.Instance != null) SoundManager.Instance.PlayBomb();
                LoseLife();
                break;
            case ItemKind.SlowTime:
                powerUps.StartSlow();
                CollectPowerUp("SLOW TIME!");
                break;
            case ItemKind.DoublePoints:
                powerUps.StartDouble();
                CollectPowerUp("DOUBLE POINTS!");
                break;
            case ItemKind.ExtraLife:
                if (lives < maxLives) hud.GainLife(lives++);
                CollectPowerUp("EXTRA LIFE!");
                break;
            default:
                if (mode == GameMode.Recipe) SliceForRecipe(item);
                else AddScore(1);
                break;
        }
    }

    // Slicing a flying piece again gives one extra point (Endless mode only)
    public void OnPieceSliced()
    {
        if (IsPlaying) AddScore(1);
    }

    // 3 veggies = x2, 4 veggies = x3, 5 or more = x4. The veggies already gave 1 point each.
    public void OnCombo(int count)
    {
        if (!IsPlaying || mode == GameMode.Recipe) return;
        int multiplier = Mathf.Min(count - 1, 4);
        hud.ShowBanner(count + " VEGGIE COMBO  x" + multiplier);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayCombo();
        AddScore(count * (multiplier - 1));
    }

    public void OnVeggieMissed(Veggie veggie)
    {
        // In Recipe mode only a wrong slice costs a life
        if (!IsPlaying || mode == GameMode.Recipe) return;
        ShakeCamera(0.25f);
        LoseLife();
    }

    private void CollectPowerUp(string message)
    {
        hud.ShowBanner(message);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPowerUp();
    }

    private void SliceForRecipe(Veggie veggie)
    {
        if (recipeOrder.IsComplete) return;
        if (!recipeOrder.TrySlice(veggie))
        {
            ShakeCamera(0.25f);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayWrong();
            LoseLife();
            return;
        }
        AddScore(1);
        if (!recipeOrder.IsComplete)
        {
            spawner.SetWanted(recipeOrder.NextVeggie);
            return;
        }

        dishesServed++;
        recipeOrder.ServeDish();
        hud.ShowBanner(recipeOrder.DishName + "  +" + recipeBonusPoints);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayOrderUp();
        AddScore(recipeBonusPoints);
        // Every dish gives a little less extra time than the one before
        time += Mathf.Max(recipeBonusTime - (dishesServed - 1) * 0.5f, 2f);
        DOVirtual.DelayedCall(1.2f, NextOrder).SetLink(gameObject);
    }

    // Orders start with 3 veggies and grow to 5
    private void NextOrder()
    {
        recipeOrder.NewOrder(spawner.VeggiePrefabs, Mathf.Min(3 + dishesServed / 2, 5));
        spawner.SetWanted(recipeOrder.NextVeggie);
    }

    private void AddScore(int amount)
    {
        score += amount * powerUps.ScoreMultiplier;
        hud.SetScore(score);
    }

    private void LoseLife()
    {
        lives--;
        hud.LoseLife(lives);
        if (lives <= 0) EndGame(false);
    }

    // timeUp = the player survived until the end, false = no lives left
    private void EndGame(bool timeUp)
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        spawner.StopSpawning();
        powerUps.StopAll();
        blade.enabled = false;

        int best = GameSession.GetBest(mode);
        bool newBest = score > best;
        if (newBest)
        {
            best = score;
            GameSession.SetBest(mode, score);
        }

        DOVirtual.DelayedCall(0.8f, () =>
        {
            gameOverPanel.Show(mode, timeUp, newBest, score, best);
            if (SoundManager.Instance == null) return;
            if (timeUp || newBest) SoundManager.Instance.PlayWin();
            else SoundManager.Instance.PlayLose();
        }).SetLink(gameObject);
    }

    private void ShakeCamera(float strength)
    {
        cameraTransform.DOComplete();
        cameraTransform.DOShakePosition(0.35f, strength, 20, 90f).SetLink(cameraTransform.gameObject);
    }

    // Wired to the Restart button in the Inspector
    public void Restart()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    // Wired to the Main Menu buttons in the Inspector
    public void GoToMainMenu()
    {
        LoadScene(mainMenuSceneName);
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(sceneName);
    }
}
