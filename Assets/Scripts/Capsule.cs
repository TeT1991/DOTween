using UnityEngine;

public class Capsule : TrabsformableObject
{
    protected override void ApplyTransformation()
    {
        Vector3 targetScale = new(2,2,2);
        Transformation.Scale(targetScale, TransforDuraton, TransformRepeats);
    }
}
