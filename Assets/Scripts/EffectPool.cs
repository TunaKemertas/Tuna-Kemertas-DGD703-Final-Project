using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Re-uses game objects (veggies, pieces, juice, splats) instead of creating and destroying them,
// so slicing does not cause frame drops.
public class EffectPool : MonoBehaviour
{
    public static EffectPool Instance { get; private set; }

    private readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> prefabOf = new Dictionary<GameObject, GameObject>();
    // Counts how often an object was handed out, so an old delayed release cannot hide it after it was re-used
    private readonly Dictionary<GameObject, int> useCount = new Dictionary<GameObject, int>();
    private readonly Vector3 hiddenPosition = new Vector3(0f, 0f, 25f);

    private void Awake()
    {
        Instance = this;
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out Stack<GameObject> stack))
        {
            stack = new Stack<GameObject>();
            pools.Add(prefab, stack);
        }

        GameObject item = null;
        while (stack.Count > 0 && item == null)
        {
            item = stack.Pop();
        }
        if (item == null)
        {
            item = Instantiate(prefab, position, rotation, transform);
            prefabOf[item] = prefab;
        }

        useCount.TryGetValue(item, out int uses);
        useCount[item] = uses + 1;
        item.transform.SetPositionAndRotation(position, rotation);
        item.transform.localScale = prefab.transform.localScale;
        item.SetActive(true);
        return item;
    }

    public void Release(GameObject item)
    {
        if (item == null) return;
        if (!prefabOf.TryGetValue(item, out GameObject prefab))
        {
            Destroy(item);
            return;
        }
        if (!item.activeSelf) return;
        item.SetActive(false);
        pools[prefab].Push(item);
    }

    public void Release(GameObject item, float delay)
    {
        StartCoroutine(ReleaseLater(item, delay, useCount[item]));
    }

    private IEnumerator ReleaseLater(GameObject item, float delay, int use)
    {
        yield return new WaitForSeconds(delay);
        if (useCount[item] == use) Release(item);
    }

    public GameObject PrefabOf(GameObject item)
    {
        return prefabOf[item];
    }

    // Creates a few copies up front and renders them once out of sight,
    // so meshes and shaders are ready before the first slice.
    public void Prewarm(GameObject prefab, int count)
    {
        if (prefab == null) return;
        var created = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            created.Add(Get(prefab, hiddenPosition, Quaternion.identity));
        }
        StartCoroutine(ReleaseAfterRender(created));
    }

    private IEnumerator ReleaseAfterRender(List<GameObject> items)
    {
        yield return null;
        yield return null;
        foreach (GameObject item in items)
        {
            Release(item);
        }
    }
}
