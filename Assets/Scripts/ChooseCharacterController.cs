using UnityEngine;

public class ChooseCharacterController : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] private GameObject dinoSprite;
    [SerializeField] private GameObject frogSrite;


    void Start()
    {
        Time.timeScale = 0.0001f;
    }

    void BeginGame()
    {
        scoreCanvas.SetActive(true);
        Time.timeScale = 1;
        this.gameObject.SetActive(false);
    }

    public void SelectDino()
    {
        frogSrite.SetActive(false);
        dinoSprite.SetActive(true);
        BeginGame();
    }

    public void SelectFrog()
    {
        dinoSprite.SetActive(false);
        frogSrite.SetActive(true);
        BeginGame();
    }
}
