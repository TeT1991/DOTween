using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ScalableCapsule : MonoBehaviour
{
    private void Awake()
    {
        int newScale = 2;
        float duration = 1;
        int repeats = -1;
        transform.DOScale(newScale, duration).SetLoops(repeats, LoopType.Yoyo);
    }
}
