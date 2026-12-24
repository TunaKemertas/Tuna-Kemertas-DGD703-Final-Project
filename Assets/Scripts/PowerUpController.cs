using UnityEngine;

// Runs the timed power-ups: Ice slows the game down, Chili doubles the points.
public class PowerUpController : MonoBehaviour
{
    [SerializeField] private PowerUpBadge slowBadge;
    [SerializeField] private PowerUpBadge doubleBadge;
    [SerializeField] private float slowDuration = 5f;
    [SerializeField] private float doubleDuration = 8f;
    [SerializeField] private float slowSpeed = 0.5f;

    private float slowLeft;
    private float doubleLeft;

    public float GameSpeed => slowLeft > 0f ? slowSpeed : 1f;
    public int ScoreMultiplier => doubleLeft > 0f ? 2 : 1;

    public void StartSlow()
    {
        slowLeft = slowDuration;
        slowBadge.Show();
        Time.timeScale = GameSpeed;
    }

    public void StartDouble()
    {
        doubleLeft = doubleDuration;
        doubleBadge.Show();
    }

    public void StopAll()
    {
        if (slowLeft > 0f) slowBadge.Hide();
        if (doubleLeft > 0f) doubleBadge.Hide();
        slowLeft = 0f;
        doubleLeft = 0f;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        float deltaTime = Time.deltaTime / Time.timeScale;

        if (slowLeft > 0f)
        {
            slowLeft -= deltaTime;
            slowBadge.SetAmount(slowLeft / slowDuration);
            if (slowLeft <= 0f)
            {
                slowBadge.Hide();
                Time.timeScale = 1f;
            }
        }
        if (doubleLeft > 0f)
        {
            doubleLeft -= deltaTime;
            doubleBadge.SetAmount(doubleLeft / doubleDuration);
            if (doubleLeft <= 0f) doubleBadge.Hide();
        }
    }
}
