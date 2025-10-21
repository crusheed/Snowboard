

using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] private TMP_Text  scoreText;
    
    private void Update()
    {
        ChangeScoreText("Score: "+playerController.Turns*100);
    }


    private void ChangeScoreText(string text)
    {
        scoreText.text = text;
    }
}
