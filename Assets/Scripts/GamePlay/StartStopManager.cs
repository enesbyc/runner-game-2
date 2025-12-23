using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartStopManager : MonoBehaviour
{
    public static bool gameStopped;
    public GameObject gameStopPanel;

    public void StartGame() {
        if (gameStopped)
        { 
            gameStopped = false;
            gameStopPanel.SetActive(false);
            Time.timeScale = 1f;
        } 
    }

    public void StopGame() {
        if (!gameStopped)
        {
            gameStopped = true;
            gameStopPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RestartGame() {
        // Oyun verilerini sıfırla
        PlayerManager.ResetGame();
        // Oyunu durdurma durumunu kapat
        gameStopped = false;
        // Sahneyi yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    } 
}
