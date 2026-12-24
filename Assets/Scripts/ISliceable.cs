using UnityEngine;

// Anything the blade can cut. The shape is a capsule (a line with a radius), so long veggies
// such as carrots are hit where they really are.
public interface ISliceable
{
    bool CanSlice { get; }
    bool CountsForCombo { get; }
    float Radius { get; }
    void GetAxis(out Vector3 start, out Vector3 end);
    void Slice(Vector3 swipeStart, Vector3 swipeEnd);
}
