using UnityEngine;

public class TrabsformableObject : MonoBehaviour
{
    protected float TransforDuraton = 1;
    protected int TransformRepeats = -1;

    protected Transformation Transformation;

    private void Awake()
    {
        Transformation = new(transform);
        ApplyTransformation();
    }

    protected virtual void ApplyTransformation() { }
}
