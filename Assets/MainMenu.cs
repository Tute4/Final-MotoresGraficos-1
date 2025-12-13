using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    string newGameScene = "Level 1";

    public void StartNewGame()
    {
        SceneManager.LoadScene(newGameScene);
        
    }
}
