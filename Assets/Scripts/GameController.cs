using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("UI - Hand Displays")]
    public Image userChoiceImage;
    public Image computerChoiceImage;

    [Header("UI - Sprites (Drag PNGs here)")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;

    [Header("UI - Score & Text")]
    public TMP_Text txtScoreYou;
    public TMP_Text txtScoreCom;
    public TMP_Text finalResultText;

    private int userScore = 0;
    private int computerScore = 0;
    private int rock = 1;
    private int paper = 2;
    private int scissors = 3;
    private bool isGameOver = false;
    private int finalWinningMoveID = 1;

    void Start()
    {
        txtScoreYou.text = "0";
        txtScoreCom.text = "0";
        finalResultText.text = "Select the button below";
        isGameOver = false;
    }

    void CheckResult(int yourResult)
    {
        int computerResult = Random.Range(1, 4); // computer random from 1 to 3

        // update the unknown image to rock paper scissor
        UpdateImage(userChoiceImage, yourResult);
        UpdateImage(computerChoiceImage, computerResult);

        if(yourResult == computerResult)
        {
            finalResultText.text = "It's a draw";
            finalResultText.color = Color.yellow;
        }
        else if ((yourResult == rock && computerResult == scissors) ||
                 (yourResult == paper && computerResult == rock) ||
                 (yourResult == scissors && computerResult == paper))
        {
            userScore++;
            finalWinningMoveID = yourResult;
            finalResultText.text = "You Win!";
            finalResultText.color = Color.green;
            txtScoreYou.text = userScore.ToString();
        }
        else
        {
            computerScore++;
            finalWinningMoveID = computerResult;
            finalResultText.text = "Computer Wins!";
            finalResultText.color = Color.red;
            txtScoreCom.text = computerScore.ToString();
        }

        CheckGameOver();
    }

    private void UpdateImage(Image targetImg, int moveID)
    {
        if (moveID == rock) targetImg.sprite = rockSprite;
        else if (moveID == paper) targetImg.sprite = paperSprite;
        else if (moveID == scissors) targetImg.sprite = scissorsSprite;
    }


    private void CheckGameOver()
    {
        if (userScore >= 3)
        {
            finalResultText.text = "GAME OVER: YOU WIN!";
            isGameOver = true;
            // save result
            PlayerPrefs.SetInt("WinningHandID", finalWinningMoveID);
            PlayerPrefs.SetString("FinalResult", "You Win!");
            // save score
            PlayerPrefs.SetInt("FinalUserScore", userScore);
            PlayerPrefs.SetInt("FinalComScore", computerScore);
            Invoke("LoadGameOver", 2f);
        }
        else if (computerScore >= 3)
        {
            finalResultText.text = "GAME OVER: YOU LOSE!";
            isGameOver = true;
            PlayerPrefs.SetInt("WinningHandID", finalWinningMoveID);
            PlayerPrefs.SetString("FinalResult", "You Lose!");
            PlayerPrefs.SetInt("FinalUserScore", userScore);
            PlayerPrefs.SetInt("FinalComScore", computerScore);
            Invoke("LoadGameOver", 2f);
        }
    }

    void LoadGameOver()
    {
        SceneManager.LoadScene("GameOverScene");
    }

    public void OnButtonClick(GameObject buttonObject)
    {
        if (isGameOver == true)
        {
            return;
        }

        int you = int.Parse(buttonObject.name.Substring(0, 1));
        CheckResult(you);
    }
}
