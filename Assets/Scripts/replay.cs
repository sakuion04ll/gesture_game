using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class replay : MonoBehaviour
{
    public Button myButton;
    // Start is called before the first frame update
    void Start()
    {
        // ボタンが押された時、StartGame関数を実行 
         myButton.onClick.AddListener(restartGame);	
    }

   void restartGame() { 
        // GameSceneをロード
        SceneManager.LoadScene("Start"); 
        
    }
}
