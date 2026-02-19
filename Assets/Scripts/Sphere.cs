using UnityEngine;

public class Sphere : TrabsformableObject
{
    protected override void ApplyTransformation()
    {
        Transformation.Move(Vector3.one, TransforDuraton, TransformRepeats);
    }
}
