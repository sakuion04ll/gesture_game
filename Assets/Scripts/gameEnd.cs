using UnityEngine;
using UnityEngine.UI;

public class gameEnd : MonoBehaviour
{
    public Text scoreText;

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        scoreText.text = "TOTAL SCORE: " + finalScore.ToString();
    }

}
