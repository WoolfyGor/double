using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField]
    List<SpriteLibrary> library;

    [SerializeField]
    Card cardPrefab;
    [SerializeField]
    Transform gameZone;

    [SerializeField]
    Card firstSelected, secondSelected;

    [SerializeField]
    int totalPairs,donePairs,flips,toWinCount;

    [SerializeField]
    GridLayoutGroup grid;

    [SerializeField]
    TMPro.TMP_Text tries, toWin;

    [SerializeField]
    CanvasGroup endGame;
    [SerializeField]
    TMPro.TMP_Text turns, result;

    private void Start()
    {
        SetupGame(MenuController.cardsSelected);    
    }
    public void SetupGame(int cardCount)
    {
     
        if (cardCount % 2 != 0)
        {
            Debug.LogError("Card count must be even!");
            return;
        }

        int animalsCount = cardCount / 2;
        System.Random rnd = new System.Random();
        totalPairs = animalsCount;
    
        List<SpriteLibrary> selectedAnimals = library
            .OrderBy(x => rnd.Next())
            .Take(animalsCount)
            .ToList();

       
        List<SpriteLibrary> cardPairs = new List<SpriteLibrary>();
        foreach (var animal in selectedAnimals)
        {
            cardPairs.Add(animal);
            cardPairs.Add(animal); // Добавляем каждое животное дважды
        }

    
        cardPairs = cardPairs.OrderBy(x => rnd.Next()).ToList();

      
        for (int i = 0; i < cardCount; i++)
        {
            Card card = Instantiate(cardPrefab, gameZone);
            SpriteLibrary animal = cardPairs[i];
            card.SetupCard(animal.sprite, animal.type,this);
        }
        grid.constraintCount = 4;
        switch (cardCount)
        {
            case 12:
                grid.cellSize = new Vector2(200, 200);
                grid.constraintCount = 3;
                toWinCount = 15;
                break;
            case 16:
                toWinCount = 25;
                grid.cellSize = new Vector2(150, 150);
                break;
            case 20:
                grid.cellSize = new Vector2(150, 150);
                toWinCount = 30;
                break;
            default:
                grid.cellSize = new Vector2(150, 150);
                break;
        }
        toWin.text = "Для победы: "+toWinCount;
        tries.text = "Попыток: " + flips;
    }

    public void PerformClick(Card card)
    {
        if(firstSelected == null)
        {
            AudioController.instance.PlayFlip();
            card.Show(0.1f,0.2f);
            firstSelected = card;
            Debug.Log("Выбрал первую " + card.name);
        
        }
        else if (secondSelected == null && card!=firstSelected)
        {
            AudioController.instance.PlayFlip();
            flips++;
            Debug.Log("Выбрал вторую " + card.name);
            card.Show(0.1f, 0.2f);
            secondSelected = card;
            bool res =  firstSelected.Compare(secondSelected.thisType);
            Debug.Log($"Результат сравнения {firstSelected.name} и {secondSelected.name} == {res}");
            tries.text = "Попыток: " + flips;
            if (res)
            {
                firstSelected.MarkDone();
                secondSelected.MarkDone();
                donePairs++;

            }
            else { 
            firstSelected.Hide(0.2f,0.5f);
            secondSelected.Hide(0.2f, 0.5f);
               
            }
            firstSelected = null;
            secondSelected = null;

            if(donePairs == totalPairs)
            {
                StartCoroutine("DelayedStart");
            }
        }
    }
    IEnumerator DelayedStart()
    {
        if (flips <= toWinCount)
            AudioController.instance.PlayWin();
        else
            AudioController.instance.PlayLose();
        endGame.blocksRaycasts = true;
        turns.text = $"Ходов {flips}/{toWinCount}";
        result.text = flips <= toWinCount ? "Успех!" : "Неудача...";

        endGame.DOFade(1, 0.5f);
        yield return null;
    }

    public void Restart()=> SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    public void ToMenu() => SceneManager.LoadScene("MenuScene");
}
[System.Serializable]
public class SpriteLibrary
{
    public AnimalType type;
    public Sprite sprite;
}