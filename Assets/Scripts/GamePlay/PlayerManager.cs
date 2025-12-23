using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TextCore.Text;
// ReSharper disable CommentTypo

public class PlayerManager : MonoBehaviour
{
    public static bool gameOver;
    public GameObject gameOverPanel;
    public Button continueButton; // Continue butonu - Unity Inspector'da atanacak
    public static bool isGameStarted;
    public static bool continueUsed = false; // Continue kullanıldı mı?
    public static Vector3 gameOverPosition = Vector3.zero; // Game over olduğunda oyuncunun pozisyonu
    public GameObject startingText;
    public static int numberOfCoins;
    public GameObject totalCollectedGarbage;
    public GameObject remainingEnergy;
    public GameObject trashBinCollected;
    public Slider remainingEnergySlider;
    public Slider trashBinCollectedSlider;
    public static double energy = 100;
    public static int trashBinCapacity = 20;
    public static int collectedTrashMaterials = 0;
    private string SELECTED_CHARACTER="SELECTED_CHARACTER";
    public GameObject[] playerGameObjects;
    public AudioSource gameOverSound;
    public static Dictionary<string, int> CollectedMaterialMap = new Dictionary<string, int>();
    
    // SONUÇ OLARAK TOPLADIĞI TÜM MATERIAL TİPLERİNİ BURADAN ALACAK
    public static Dictionary<string, int> LastCollectedMaterialMap = new Dictionary<string, int>();
    public static List<string> MaterialTypes = new List<string>();

    // Start is called before the first frame update
    void Start()
    {
        // Her oyun başladığında continue flag'ini sıfırla
        continueUsed = false;
        
        // MaterialTypes listesini sadece boşsa doldur
        if (MaterialTypes.Count == 0)
        {
            MaterialTypes.Add("Metal");
            MaterialTypes.Add("Glass");
            MaterialTypes.Add("Porcelain");
            MaterialTypes.Add("Food");
            MaterialTypes.Add("Wood");
            MaterialTypes.Add("Bone");
        }
        CreateMaterialTypeMap(true);
        
        // gameOverSound'u durdur ve Play On Awake'ini kapat
        if (gameOverSound != null)
        {
            gameOverSound.playOnAwake = false;
            gameOverSound.Stop();
        }
        
        PlayerController.gameOverSound = gameOverSound;
        trashBinCollectedSlider.maxValue = trashBinCapacity;
        spawnSelectedCharacter();
        
        // Oyun verilerini sıfırla
        ResetGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            //Time.timeScale = 0; //oyunu donduruyor.
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                
                // Continue butonunu kontrol et: eğer continue kullanıldıysa pasif yap
                if (continueButton != null)
                {
                    continueButton.interactable = !continueUsed;
                }
            }
        }
        else
        {
            // Game over değilse paneli kapat
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
        }

        totalCollectedGarbage.GetComponent<TextMeshProUGUI>().text=numberOfCoins.ToString();

        remainingEnergy.GetComponent<TextMeshProUGUI>().text = energy.ToString();
        remainingEnergySlider.value = System.Convert.ToInt32(energy);

        trashBinCollected.GetComponent<TextMeshProUGUI>().text = collectedTrashMaterials.ToString() + " / " + trashBinCapacity.ToString();
        trashBinCollectedSlider.value = collectedTrashMaterials;

        if (SwipeManager.tap)
        {
            isGameStarted = true;
            Destroy(startingText);
        }

    }


    public static void decreaseEnergy(int amount)
    {
        if (energy - amount <= 0)
            energy = 0;
        else
            energy -= amount;
    }

    public static void increaseEnergy(int amount)
    {
        if (energy + amount >= 100)
            energy = 100;
        else
            energy += amount;
    }



    public static void emptyingTrashBin()
    {
        numberOfCoins += collectedTrashMaterials;
        collectedTrashMaterials = 0;
        CreateMaterialTypeMap(false);
    }

    public static void increaseCollectedTrashBinMaterial(int amount)
    {
        if (collectedTrashMaterials + amount >= trashBinCapacity)
            collectedTrashMaterials = trashBinCapacity;
        else
            collectedTrashMaterials += amount;
    }
    
    public static void IncreaseCollectedMaterialByType(string type)
    {
        int a = CollectedMaterialMap[type];
        CollectedMaterialMap[type] = a+1;
    }
    
    public static void CreateMaterialTypeMap(bool isFirst)
    {
        if (isFirst)
        {
            foreach (string materialType in MaterialTypes)
            {
                CollectedMaterialMap[materialType] = 0;
                LastCollectedMaterialMap[materialType] = 0;
            }
        }
        else
        {
            foreach (string materialType in MaterialTypes)
            {
                LastCollectedMaterialMap[materialType] += CollectedMaterialMap[materialType];
                CollectedMaterialMap[materialType] = 0;
            }
            Debug.Log(LastCollectedMaterialMap);
        }
    }

    void spawnSelectedCharacter()
    {
        string selectedCharacter = PlayerPrefs.GetString(SELECTED_CHARACTER);
        bool isSelected = false;
        foreach (var player in playerGameObjects)
        {
            if (player.name.Equals(selectedCharacter))
            {
                player.SetActive(true);
                isSelected = true;
            }
            else
            {
                player.SetActive(false);
            }
        }
        if (!isSelected)
        {
            playerGameObjects[0].SetActive(true);
        }
    }

    // Oyun verilerini sıfırla - restart butonuna basıldığında çağrılır
    public static void ResetGame()
    {
        // Tüm oyun verilerini sıfırla
        numberOfCoins = 0;
        energy = 100;
        collectedTrashMaterials = 0;
        gameOver = false;
        isGameStarted = false;
        continueUsed = false; // Continue flag'ini de sıfırla
        gameOverPosition = Vector3.zero;
        
        // PlayerController'daki static değişkenleri sıfırla
        PlayerController.numberOfCoins = 0;
        PlayerController.isGameOver = false;
        
        // CharacterControllerTest'teki static değişkenleri sıfırla
        CharacterControllerTest.isGameOver = false;
        
        // Material map'leri sıfırla
        if (MaterialTypes.Count > 0)
        {
            foreach (string materialType in MaterialTypes)
            {
                CollectedMaterialMap[materialType] = 0;
                LastCollectedMaterialMap[materialType] = 0;
            }
        }
        
        Time.timeScale = 1;
    }
    
    // Game over olduğunda oyuncu pozisyonunu kaydet
    public static void SaveGameOverPosition(Vector3 position)
    {
        gameOverPosition = position;
    }
}