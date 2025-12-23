using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
public class SceneController : MonoBehaviour
{  
    public void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void goToMainMenuScene(){
        // Time scale'i her zaman normale döndür (animasyonların çalışması için)
        Time.timeScale = 1f;
        // Ana menüye git
        SceneManager.LoadScene("MainMenu");
    }
}
