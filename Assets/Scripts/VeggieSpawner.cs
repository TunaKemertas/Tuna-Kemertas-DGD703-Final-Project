using UnityEngine;

// Throws veggies and bombs up from below the screen. Gets faster over time.
public class VeggieSpawner : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Veggie[] veggiePrefabs;
    [SerializeField] private Veggie bombPrefab;
    [SerializeField] private float startInterval = 1.8f;
    [SerializeField] private float minInterval = 0.75f;
    [SerializeField] private float rampTime = 50f;
    [SerializeField] private float bombChance = 0.12f;
    [SerializeField] private float gravity = 7.5f;

    private bool spawning;
    private float timer;
    private float elapsed;

    private void Awake()
    {
        Physics.gravity = new Vector3(0f, -gravity, 0f);
    }

    private void Start()
    {
        // Get meshes, shaders and effects ready before the first slice
        foreach (Veggie prefab in veggiePrefabs)
        {
            prefab.PrewarmEffects(3);
        }
        bombPrefab.PrewarmEffects(1);
    }

    public void StartSpawning()
    {
        spawning = true;
        timer = 1.2f;
        elapsed = 0f;
    }

    public void StopSpawning()
    {
        spawning = false;
    }

    private void Update()
    {
        if (!spawning) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnWave();
            timer = Mathf.Lerp(startInterval, minInterval, elapsed / rampTime);
        }
    }

    private void SpawnWave()
    {
        // Start gently: one veggie at a time, bigger waves later
        int maxCount = elapsed < 10f ? 1 : (elapsed < 25f ? 2 : 4);
        int count = Random.Range(1, maxCount + 1);
        for (int i = 0; i < count; i++)
        {
            bool spawnBomb = elapsed > 8f && Random.value < bombChance;
            Spawn(spawnBomb ? bombPrefab : veggiePrefabs[Random.Range(0, veggiePrefabs.Length)]);
        }
    }

    private void Spawn(Veggie prefab)
    {
        float distance = Mathf.Abs(gameCamera.transform.position.z);
        float halfHeight = distance * Mathf.Tan(gameCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfWidth = halfHeight * gameCamera.aspect;

        float x = Random.Range(-halfWidth * 0.7f, halfWidth * 0.7f);
        Vector3 position = new Vector3(x, -halfHeight - 1f, 0f);

        // Speed needed to reach somewhere in the upper part of the screen
        float peakHeight = Random.Range(1.25f, 1.8f) * halfHeight;
        float upSpeed = Mathf.Sqrt(2f * gravity * peakHeight);
        float sideSpeed = -x * Random.Range(0.15f, 0.35f);

        Veggie veggie = EffectPool.Instance.Get(prefab.gameObject, position, Random.rotation).GetComponent<Veggie>();
        Vector3 spin = Random.insideUnitSphere * 4f;
        veggie.Launch(new Vector3(sideSpeed, upSpeed, 0f), spin, -halfHeight - 1.5f);
    }
}
