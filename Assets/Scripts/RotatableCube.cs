using DG.Tweening;
using UnityEngine;

public class RotatableCube: MonoBehaviour
{
    private void Awake()
    {
        float duration = 1;
        int repeats = -1;
        float speed = 100;
        transform.DORotate(Vector3.right * speed, duration, RotateMode.Fast).SetLoops(repeats, LoopType.Incremental);
    }
}
