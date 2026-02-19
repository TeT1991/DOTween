using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Cylinder : TrabsformableObject
{
    protected override void ApplyTransformation()
    {
        Material material = GetComponent<MeshRenderer>().material;

        Transformation.ChangeColor(material,Color.green, TransforDuraton, TransformRepeats);
    }
}