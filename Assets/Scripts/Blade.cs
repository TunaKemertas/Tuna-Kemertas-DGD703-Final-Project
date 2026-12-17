using System.Collections.Generic;
using UnityEngine;

// Follows the finger / mouse. Fast swipes slice the veggies they pass through.
public class Blade : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private float minSliceSpeed = 6f;
    [SerializeField] private float bladeRadius = 0.2f;
    [SerializeField] private float depth = -1f;

    private readonly List<Veggie> hitBuffer = new List<Veggie>();
    private Vector3 lastPosition;
    private bool slicing;
    private int comboCount;

    private void OnDisable()
    {
        StopSlice();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            StopSlice();
            return;
        }

        if (Input.GetMouseButtonDown(0)) StartSlice();
        else if (Input.GetMouseButtonUp(0)) StopSlice();
        else if (slicing) ContinueSlice();
    }

    private Vector3 PointerWorldPosition()
    {
        Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, depth));
        plane.Raycast(ray, out float enter);
        return ray.GetPoint(enter);
    }

    private void StartSlice()
    {
        Vector3 position = PointerWorldPosition();
        transform.position = position;
        lastPosition = position;
        trail.Clear();
        trail.emitting = true;
        slicing = true;
        comboCount = 0;
    }

    private void StopSlice()
    {
        if (!slicing) return;
        slicing = false;
        trail.emitting = false;
        if (comboCount >= 3 && GameManager.Instance != null)
        {
            GameManager.Instance.OnCombo(comboCount);
        }
        comboCount = 0;
    }

    private void ContinueSlice()
    {
        Vector3 position = PointerWorldPosition();
        transform.position = position;

        Vector3 move = position - lastPosition;
        float speed = move.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        if (speed >= minSliceSpeed && GameManager.Instance != null)
        {
            hitBuffer.Clear();
            hitBuffer.AddRange(GameManager.Instance.ActiveVeggies);
            foreach (Veggie veggie in hitBuffer)
            {
                if (veggie == null || veggie.IsSliced) continue;
                if (DistanceToSegment(veggie.transform.position, lastPosition, position) <= veggie.Radius + bladeRadius)
                {
                    if (!veggie.IsBomb) comboCount++;
                    veggie.Slice(move.normalized);
                }
            }
        }
        lastPosition = position;
    }

    // Distance in the screen plane (x, y) from a point to a line segment
    private static float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)
    {
        Vector2 p = point, start = a, end = b;
        Vector2 segment = end - start;
        float lengthSquared = segment.sqrMagnitude;
        if (lengthSquared < 0.000001f) return Vector2.Distance(p, start);
        float t = Mathf.Clamp01(Vector2.Dot(p - start, segment) / lengthSquared);
        return Vector2.Distance(p, start + segment * t);
    }
}
