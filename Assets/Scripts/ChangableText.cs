using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChangableText : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Awake()
    {
        string newText = "Текст заменился";
        int repeats = -1;
        float duration = 3;

        _text.DOText(newText, duration).SetLoops(repeats);
    }
}
