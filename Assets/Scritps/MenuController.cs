using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public static int cardsSelected;
    public void ExitGame() => Application.Quit();

    [SerializeField] 
    GameObject mainMenu, difficultyMenu;
    public void ToDifficulty()
    {
        mainMenu.SetActive(false);
        difficultyMenu.SetActive(true);
    }

    public void SelectDifficulty(int cards)
    {
        cardsSelected = cards;
        SceneManager.LoadScene("GameScene");
    }
}
