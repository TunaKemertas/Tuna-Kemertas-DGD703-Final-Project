using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Re-uses game objects (veggies, halves, juice, splats) instead of creating and destroying them,
// so slicing does not cause frame drops.
public class EffectPool : MonoBehaviour
{
    private static EffectPool instance;

    private readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> prefabOf = new Dictionary<GameObject, GameObject>();
    private readonly Vector3 hiddenPosition = new Vector3(0f, 0f, 25f);

    public static EffectPool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameObject("EffectPool").AddComponent<EffectPool>();
            }
            return instance;
        }
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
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
            item = Instantiate(prefab, transform);
            prefabOf[item] = prefab;
        }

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
        StartCoroutine(ReleaseLater(item, delay));
    }

    private IEnumerator ReleaseLater(GameObject item, float delay)
    {
        yield return new WaitForSeconds(delay);
        Release(item);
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
