using System.Collections.Generic;
using UnityEngine;

// Throws veggies, bombs and power-ups up from below the screen. Gets faster over time.
public class VeggieSpawner : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Veggie[] veggiePrefabs;
    [SerializeField] private Veggie bombPrefab;
    [SerializeField] private Veggie[] powerUpPrefabs;

    [Header("Speed")]
    [SerializeField] private float startInterval = 1.7f;
    [SerializeField] private float minInterval = 0.8f;
    [SerializeField] private float rampTime = 50f;
    [SerializeField] private float gravity = 7.5f;

    [Header("Bombs and power-ups")]
    [SerializeField] private float bombChance = 0.3f;
    [SerializeField] private float firstBombTime = 8f;
    [SerializeField] private float powerUpInterval = 11f;

    private const int LaneCount = 5;

    private readonly List<int> freeLanes = new List<int>();
    private GameMode mode;
    private Veggie wanted;
    private bool spawning;
    private float timer;
    private float elapsed;
    private float powerUpTimer;

    public Veggie[] VeggiePrefabs => veggiePrefabs;

    private void Awake()
    {
        Physics.gravity = new Vector3(0f, -gravity, 0f);
    }

    private void Start()
    {
        // Get meshes, shaders and effects ready before the first slice
        foreach (Veggie prefab in veggiePrefabs) prefab.PrewarmEffects();
        foreach (Veggie prefab in powerUpPrefabs) prefab.PrewarmEffects();
        bombPrefab.PrewarmEffects();
    }

    public void StartSpawning(GameMode gameMode)
    {
        mode = gameMode;
        spawning = true;
        timer = 1f;
        elapsed = 0f;
        powerUpTimer = powerUpInterval;
    }

    public void StopSpawning()
    {
        spawning = false;
    }

    // Recipe mode: this veggie is needed next, so it has to appear often
    public void SetWanted(Veggie veggie)
    {
        wanted = veggie;
    }

    private void Update()
    {
        if (!spawning) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        powerUpTimer -= Time.deltaTime;
        if (timer > 0f) return;

        SpawnWave();
        timer = Mathf.Lerp(startInterval, minInterval, elapsed / rampTime);
    }

    private void SpawnWave()
    {
        // Every item of a wave gets its own lane, so they never cover each other
        freeLanes.Clear();
        for (int i = 0; i < LaneCount; i++) freeLanes.Add(i);
        float drift = Random.Range(0.06f, 0.13f);

        if (mode == GameMode.Recipe)
        {
            if (wanted != null && Random.value < 0.75f) Spawn(wanted, TakeLane(), drift);
            int others = Random.Range(1, 3);
            for (int i = 0; i < others; i++) Spawn(RandomVeggie(), TakeLane(), drift);
            return;
        }

        // Start gently: one veggie at a time, bigger waves later
        int maxCount = elapsed < 8f ? 1 : (elapsed < 20f ? 3 : 4);
        int minCount = elapsed < 20f ? 1 : 2;
        int count = Random.Range(minCount, maxCount + 1);

        if (elapsed > firstBombTime && Random.value < bombChance)
        {
            // Playtest fix: the lanes next to a bomb stay empty, so no veggie flies through it
            int lane = TakeLane();
            Spawn(bombPrefab, lane, drift);
            freeLanes.Remove(lane - 1);
            freeLanes.Remove(lane + 1);
        }
        if (powerUpTimer <= 0f && freeLanes.Count > 0)
        {
            powerUpTimer = powerUpInterval * Random.Range(0.8f, 1.2f);
            Spawn(powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)], TakeLane(), drift);
        }
        for (int i = 0; i < count && freeLanes.Count > 0; i++) Spawn(RandomVeggie(), TakeLane(), drift);
    }

    private Veggie RandomVeggie()
    {
        return veggiePrefabs[Random.Range(0, veggiePrefabs.Length)];
    }

    private int TakeLane()
    {
        int index = Random.Range(0, freeLanes.Count);
        int lane = freeLanes[index];
        freeLanes.RemoveAt(index);
        return lane;
    }

    private void Spawn(Veggie prefab, int lane, float drift)
    {
        float distance = Mathf.Abs(gameCamera.transform.position.z);
        float halfHeight = distance * Mathf.Tan(gameCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfWidth = halfHeight * gameCamera.aspect;

        float laneWidth = halfWidth * 1.5f / LaneCount;
        float x = (lane - (LaneCount - 1) * 0.5f + Random.Range(-0.15f, 0.15f)) * laneWidth;
        Vector3 position = new Vector3(x, -halfHeight - 1f, 0f);

        // Speed needed to reach somewhere in the upper part of the screen
        float peakHeight = Random.Range(1.3f, 1.75f) * halfHeight;
        float upSpeed = Mathf.Sqrt(2f * gravity * peakHeight);

        Veggie item = EffectPool.Instance.Get(prefab.gameObject, position, Random.rotation).GetComponent<Veggie>();
        item.Launch(new Vector3(-x * drift, upSpeed, 0f), Random.insideUnitSphere * 3.5f, -halfHeight - 1.5f);
    }
}
