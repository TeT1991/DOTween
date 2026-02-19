using UnityEngine;

public class Cube : TrabsformableObject
{
    protected override void ApplyTransformation()
    {
        Transformation.Rotate(Vector3.one, TransforDuraton, TransformRepeats);
    }
}
