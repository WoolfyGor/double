using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Experimental.GlobalIllumination;

public class Card : MonoBehaviour
{
    [SerializeField]
    public Image animalHolder,thisImage;
    public AnimalType thisType;
    public bool isDone;
    GameController game;
    public Sequence seq;

    public void SetupCard(Sprite image,AnimalType type, GameController game)
    {
        thisImage = GetComponent<Image>();
        animalHolder.sprite = image;
        thisType = type;
        this.game = game;
        Hide();
    }

    public bool Compare(AnimalType otherType) => otherType == thisType;

    public void OnClick()
    {
        if(!isDone)
            game.PerformClick(this);
    }

    public void Show(float duration = 0, float delay = 0)
    {
        if (seq.IsActive())
            seq.Complete();
        seq = DOTween.Sequence();
        seq.SetEase(Ease.Linear);
        seq.AppendInterval(delay);
        seq.Append(animalHolder.rectTransform.DORotate(new Vector3(0, 0, 0), duration));
        seq.Play();
    }

    public void Hide(float duration = 0, float delay = 0)
    {
        seq = DOTween.Sequence();
        seq.SetEase(Ease.Linear);
        seq.AppendInterval(delay);
        seq.Append(animalHolder.rectTransform.DORotate(new Vector3(0, 90, 0), duration));
        seq.Play();
    }

    public void MarkDone()
    {
        Show(0);
        Show(0);
        thisImage.DOColor(Color.lawnGreen, 0.5f);
        isDone = true;
    }
}
public enum AnimalType
{
    Turtle,
    Frog,
    Crab,
    OrangeCat,
    Wolf,
    Pig,
    Sheep,
    Hedgehog,
    Chicken,
    SmallChicken
}