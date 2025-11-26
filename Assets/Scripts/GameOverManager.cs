using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class GameOverManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text resultText;
    public TMP_Text finalScoreText;
    public Image winningHandImage; 

    [Header("Sprites (Drag from Project)")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;

    void Start()
    {
        string resultMessage = PlayerPrefs.GetString("FinalResult", "Game Over");
        resultText.text = resultMessage;

        if (resultMessage == "You Win!") resultText.color = Color.green;
        else resultText.color = Color.red;

        int handID = PlayerPrefs.GetInt("WinningHandID", 1); 

        switch (handID)
        {
            case 1:
                winningHandImage.sprite = rockSprite;
                break;
            case 2:
                winningHandImage.sprite = paperSprite;
                break;
            case 3:
                winningHandImage.sprite = scissorsSprite;
                break;
        }

        int uScore = PlayerPrefs.GetInt("FinalUserScore", 0);
        int cScore = PlayerPrefs.GetInt("FinalComScore", 0);

        finalScoreText.text = "Final Score: " + uScore + " - " + cScore;
    }
    public void LoadMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }
}