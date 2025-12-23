using UnityEngine.SceneManagement;
using UnityEngine;
using GamePlay;
public class EventManager : MonoBehaviour
{
  
    public void ReplayGame()
    {
        // Oyun verilerini sıfırla
        PlayerManager.ResetGame();
        // Sahneyi yeniden yükle
        SceneManager.LoadScene("Level");
    }

    public void QuitGame() 
    {
        Application.Quit();
    }
    
    public void CollectCoins()
    {
        // Toplanan altınları PlayerPrefs'e kaydet
        int collectedCoins = PlayerManager.numberOfCoins;
        if (collectedCoins > 0)
        {
            string TOTAL_GOLD = "TOTAL_GOLD";
            int oldValue = PlayerPrefs.GetInt(TOTAL_GOLD, 0);
            PlayerPrefs.SetInt(TOTAL_GOLD, oldValue + collectedCoins);
        }
        
        // Ana menüye yönlendir
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    
    public void ContinueGame()
    {
        // Continue daha önce kullanıldıysa hiçbir şey yapma
        if (PlayerManager.continueUsed)
        {
            return;
        } 
        
        // Continue kullanıldı flag'ini set et
        PlayerManager.continueUsed = true;
        
        // Enerjiyi güncelle: 50'den düşükse 50 yap, değilse mevcut enerjiyi koru
        if (PlayerManager.energy < 50)
        {
            PlayerManager.energy = 50;
        }
        
        // Game over flag'ini kapat (panel kapanması için önce false yap)
        PlayerManager.gameOver = false;
        
        // Game over panelini kapat
        PlayerManager playerManager = FindObjectOfType<PlayerManager>();
        if (playerManager != null && playerManager.gameOverPanel != null)
        {
            playerManager.gameOverPanel.SetActive(false);
        }
        
        // PlayerController ve CharacterControllerTest'teki game over flag'lerini kapat
        PlayerController.isGameOver = false;
        CharacterControllerTest.isGameOver = false;
        
        // Aktif oyuncuyu bul
        GameObject activePlayer = FindActivePlayer();
        if (activePlayer == null)
        {
            return;
        }
        
        // Oyuncuyu kaldığı yerin biraz ilerisine taşı (50 birim ileri)
        Vector3 continuePosition = PlayerManager.gameOverPosition;
        if (continuePosition == Vector3.zero)
        {
            // Eğer pozisyon kaydedilmemişse, aktif oyuncunun mevcut pozisyonunu al
            continuePosition = activePlayer.transform.position;
        }
        continuePosition.z += 50f; // 50 birim ileriye taşı
        
        // CharacterController kullanılıyorsa, önce disable et
        CharacterController charController = activePlayer.GetComponent<CharacterController>();
        if (charController != null)
        {
            charController.enabled = false;
            activePlayer.transform.position = continuePosition;
            charController.enabled = true;
        }
        else
        {
            activePlayer.transform.position = continuePosition;
        }
        
        // Continue pozisyonunun 40 birim alanındaki engelleri temizle
        WayController.ClearBarriersInArea(continuePosition, 40f);
        
        // PlayerController için durumu sıfırla
        PlayerController playerController = activePlayer.GetComponent<PlayerController>();
        if (playerController != null)
        {
            // Enerji sıfırlama flag'lerini sıfırla
            playerController.ResetEnergyZeroState();
            
            // Hızı tekrar başlat
            playerController.forwardSpeed = playerController.maxSpeed * 0.5f; // Yarı hızda başlat
        }
        
        // CharacterControllerTest için durumu sıfırla
        CharacterControllerTest characterController = activePlayer.GetComponent<CharacterControllerTest>();
        if (characterController != null)
        {
            // Enerji sıfırlama flag'lerini sıfırla
            characterController.ResetEnergyZeroState();
            
            // Hızı tekrar başlat
            characterController.ForwardSpeed = characterController.maxSpeed * 0.5f; // Yarı hızda başlat
        }
        
        // Animasyonları sıfırla ve başlangıç durumuna döndür
        Animator animator = activePlayer.GetComponent<Animator>();
        if (animator != null)
        {
            // Tüm animasyon flag'lerini sıfırla
            animator.SetBool("isGameOver", false);
            animator.SetBool("isRunning", true);
            animator.SetBool("isSleeping", false);
            animator.SetBool("isJumping", false);
            animator.SetBool("isRolling", false);
            
            // Running animasyonunu oynat
            if (animator.HasState(0, Animator.StringToHash("Running")))
            {
                animator.Play("Running");
            }
            else if (animator.HasState(0, Animator.StringToHash("Run")))
            {
                animator.Play("Run");
            }
        }
        
        // Time scale'i normale döndür
        Time.timeScale = 1f;
    }
    
    private GameObject FindActivePlayer()
    {
        // PlayerManager'daki playerGameObjects dizisinden aktif olanı bul
        PlayerManager playerManager = FindObjectOfType<PlayerManager>();
        if (playerManager != null && playerManager.playerGameObjects != null)
        {
            foreach (GameObject player in playerManager.playerGameObjects)
            {
                if (player != null && player.activeSelf)
                {
                    return player;
                }
            }
        }
        
        // Eğer bulunamazsa, sahne içindeki PlayerController veya CharacterControllerTest'i bul
        PlayerController playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            return playerController.gameObject;
        }
        
        CharacterControllerTest characterController = FindObjectOfType<CharacterControllerTest>();
        if (characterController != null)
        {
            return characterController.gameObject;
        }
        
        return null;
    }

}

