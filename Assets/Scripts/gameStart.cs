using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class gameStart : MonoBehaviour
{
    public Button myButton;
   
    
    void Start()
    {
        // ボタンが押された時、StartGame関数を実行 
         myButton.onClick.AddListener(StartGame);	
    }

    void StartGame() { 
        // GameSceneをロード
        SceneManager.LoadScene("MainScene"); 
        
    }
    
}

    