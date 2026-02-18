using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(MeshRenderer))]
public class ColoringCylinder : MonoBehaviour
{
    private Material _material;
    private void Awake()
    {
        _material = GetComponent<MeshRenderer>().material;

        float duration = 1;
        int repeats = -1;
        _material.DOColor(Color.green, duration).SetLoops(repeats, LoopType.Yoyo);

    }
}
