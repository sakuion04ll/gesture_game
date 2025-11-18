using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text timerText;
    public Text scoreText;
    public float gameDuration = 30f;

    private float timeRemaining;
    private int score = 0;
    private int fanCount = 6; // うちわの枚数
    private bool isGameActive = true;

    void Start()
    {
        timeRemaining = gameDuration;
    }

    void Update()
    {
        if (isGameActive)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "TIME: " + Mathf.CeilToInt(timeRemaining).ToString();

            if (timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    public void FanDefeated()
    {
        // スコア加算
        score += Mathf.CeilToInt(timeRemaining) * 10;
        scoreText.text = "SCORE: " + score;

        // 残りのうちわを1枚減らす
        fanCount--;

        if (fanCount <= 0)
        {
            EndGame();
        }
    }


    private void EndGame()
    {
        isGameActive = false;
        // クリア判定
        if (fanCount <= 0)
        {
            GameResultManager.isGameClear = true;
        }
        else
        {
            GameResultManager.isGameClear = false;
        }
        PlayerPrefs.SetInt("FinalScore", score);
        SceneManager.LoadScene("End");
    }
}
