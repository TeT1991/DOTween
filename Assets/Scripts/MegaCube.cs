using UnityEngine;

public class MegaCube : TrabsformableObject
{
    protected override void ApplyTransformation()
    {
        Vector3 targetScale = new(2, 2, 2);

        Transformation.Move(Vector3.zero, TransforDuraton, TransformRepeats);
        Transformation.Rotate(Vector3.one, TransforDuraton, TransformRepeats);
        Transformation.Scale(targetScale, TransforDuraton, TransformRepeats);
    }
}
