using DG.Tweening;
using UnityEngine;

public class Transformation
{
    private readonly Transform _transform;

    public Transformation(Transform transfrom)
    {
        _transform = transfrom;
    }

    public void Move(Vector3 targetPositon, float duratiuon, int repeats)
    {
        _transform.DOMove(targetPositon, duratiuon).SetLoops(repeats, LoopType.Yoyo);
    }

    public void Rotate(Vector3 targetPositon, float duratiuon, int repeats)
    {
        float speed = 100;
        _transform.DORotate(targetPositon * speed, duratiuon).SetLoops(repeats, LoopType.Yoyo);
    }

    public void Scale(Vector3 targetPositon, float duratiuon, int repeats)
    {
        _transform.DOScale(targetPositon, duratiuon).SetLoops(repeats, LoopType.Yoyo);
    }

    public void ChangeColor(Material material, Color targetColor, float duration, int repeats)
    {
        material.DOColor(targetColor, duration).SetLoops(repeats, LoopType.Yoyo);
    }
}