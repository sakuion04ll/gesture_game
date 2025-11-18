using UnityEngine;
using UnityEngine.UI;

public class result : MonoBehaviour
{
    public Text resultText;

    void Start()
    {
        if (GameResultManager.isGameClear)
        {
            resultText.text = "GAME CLEAR";
        }
        else
        {
            resultText.text = "GAME OVER";
        }
    }
}


