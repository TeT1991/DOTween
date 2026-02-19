using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Awake()
    {
        ChangeText();
    }

    private void ChangeText()
    {
        float duration = 2;
        int repeats = -1;

        string standartText = _text.text;
        string firstText = "Этот текст дополнился";
        string secondText = "TextChangedAgain";

        var sequence = DOTween.Sequence();

        sequence.Append(_text.DOText(firstText, duration).SetRelative())
            .Append(_text.DOText(secondText, duration, false, ScrambleMode.All))
            .Append(_text.DOText(standartText, duration).SetRelative()).SetLoops(repeats, LoopType.Yoyo);
    }
}
