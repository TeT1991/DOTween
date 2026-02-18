using UnityEngine;
using DG.Tweening;

public class TransformableCube : MonoBehaviour
{
    private void Awake()
    {
        int newScale = 2;
        float duration = 1;
        int repeats = -1;
        float rotationSpeed = 100;
        transform.DOMove(Vector3.up, duration).SetLoops(repeats, LoopType.Yoyo);
        transform.DORotate(Vector3.right * rotationSpeed, duration, RotateMode.Fast).SetLoops(repeats, LoopType.Incremental);
        transform.DOScale(newScale, duration).SetLoops(repeats, LoopType.Yoyo);
    }
}
