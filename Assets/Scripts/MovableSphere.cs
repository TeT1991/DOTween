using UnityEngine;
using DG.Tweening;

public class MovableSphere : MonoBehaviour
{
    private void Awake()
    {
        float duration = 1;
        int repeats = -1;
        transform.DOMove(Vector3.one, duration).SetLoops(repeats,LoopType.Yoyo);
    }
}
