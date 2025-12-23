using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Scripts.CharacterSelection;

public class PopupManager : MonoBehaviour
{

    public GameObject dailyRewardPopup;

    public GameObject settingPopup;

    private Canvas dailyRewardCanvas;
    private Canvas settingsCanvas;
    private int dailyRewardOriginalSortingOrder = 0;
    private int settingsOriginalSortingOrder = 0;
    
    public GameObject characterPlatform;
    private CharacterManager characterManager;
    private bool isAnyPopupOpen = false;

    private void Start()
    {
        // Find Canvas components for both popups
        if (dailyRewardPopup != null)
        {
            dailyRewardCanvas = dailyRewardPopup.GetComponentInParent<Canvas>();
            if (dailyRewardCanvas != null)
            {
                dailyRewardOriginalSortingOrder = dailyRewardCanvas.sortingOrder;
            }
        }
        
        if (settingPopup != null)
        {
            settingsCanvas = settingPopup.GetComponentInParent<Canvas>();
            if (settingsCanvas != null)
            {
                settingsOriginalSortingOrder = settingsCanvas.sortingOrder;
            }
        }
        
        // Ensure platform reference
        characterPlatform = GetOrFindPlatform();
        
        // Find CharacterManager - use coroutine to wait if needed
        StartCoroutine(InitializeCharacterManager());

        // Ensure initial visibility matches current popup state (in case scene opens with a popup active)
        RefreshCharacterVisibility();
    }
    
    private IEnumerator InitializeCharacterManager()
    {
        // Wait a frame to ensure CharacterManager is initialized
        yield return null;
        
        // Try to find CharacterManager
        characterManager = CharacterManager.Instance;
        
        // If still null, try finding it in the scene
        if (characterManager == null)
        {
            CharacterManager foundManager = FindObjectOfType<CharacterManager>();
            if (foundManager != null)
            {
                characterManager = foundManager;
            }
        }
    }

    private GameObject GetOrFindPlatform(bool includeInactive = false)
    {
        if (characterPlatform != null) return characterPlatform;

        // Try active objects first
        var found = GameObject.Find("Character_Platform");
        if (found != null) return found;

        if (includeInactive)
        {
            // Search inactive objects
            var all = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (var go in all)
            {
                if (go != null && go.name == "Character_Platform")
                {
                    return go;
                }
            }
        }
        return null;
    }

    private void SetCharacterVisibility(bool visible)
    {
        // Hide/show character - try multiple methods
        bool characterHidden = false;
        
        // Method 1: Use CharacterManager
        if (characterManager != null)
        {
            CharacterInfo currentChar = characterManager.GetCurrentCharacterType();
            if (currentChar != null && currentChar.gameObject != null)
            {
                currentChar.gameObject.SetActive(visible);
                characterHidden = true;
            }
            else
            {
                // Try using the SetCharacterVisibility method
                characterManager.SetCharacterVisibility(visible);
                characterHidden = true;
            }
        }
        
        // Method 2: If CharacterManager didn't work, find character in SpawnPoint
        if (!characterHidden)
        {
            GameObject spawnPoint = GameObject.Find("SpawnPoint");
            if (spawnPoint != null && spawnPoint.transform.childCount > 0)
            {
                for (int i = 0; i < spawnPoint.transform.childCount; i++)
                {
                    Transform child = spawnPoint.transform.GetChild(i);
                    if (child != null && child.gameObject != null)
                    {
                        child.gameObject.SetActive(visible);
                        characterHidden = true;
                    }
                }
            }
        }
        
        // Method 3: Find character by searching for CharacterInfo component
        if (!characterHidden)
        {
            CharacterInfo[] allCharacters = FindObjectsOfType<CharacterInfo>();
            foreach (CharacterInfo charInfo in allCharacters)
            {
            if (charInfo != null && charInfo.gameObject != null)
            {
                charInfo.gameObject.SetActive(visible);
                characterHidden = true;
            }
            }
        }
        
        // Hide/show platform
        characterPlatform = GetOrFindPlatform(includeInactive: !visible);
        if (characterPlatform != null)
        {
            characterPlatform.SetActive(visible);
        }

        // Fallback: hide/show specific runtime character name if spawned with a different reference
        GameObject croc = GameObject.Find("Crocodile_General(Clone)");
        if (croc != null)
        {
            croc.SetActive(visible);
        }
        else
        {
            // search inactive too
            var all = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (var go in all)
            {
                if (go != null && go.name == "Crocodile_General(Clone)")
                {
                    go.SetActive(visible);
                    break;
                }
            }
        }
    }

    private void UpdateCanvasSortingOrder(Canvas canvas, int originalOrder, bool bringToFront)
    {
        if (canvas != null)
        {
            if (bringToFront)
            {
                canvas.sortingOrder = 100;
            }
            else
            {
                canvas.sortingOrder = originalOrder;
            }
        }
    }

    private void RefreshCharacterVisibility()
    {
        isAnyPopupOpen = (dailyRewardPopup != null && dailyRewardPopup.activeSelf)
                      || (settingPopup != null && settingPopup.activeSelf);

        SetCharacterVisibility(!isAnyPopupOpen);
    }

    public void changeDailyPopupVisibility(bool visibility){
        if(dailyRewardPopup!=null){
            dailyRewardPopup.SetActive(visibility);
            
            // Ensure we have the Canvas reference
            if (dailyRewardCanvas == null && dailyRewardPopup.activeInHierarchy)
            {
                dailyRewardCanvas = dailyRewardPopup.GetComponentInParent<Canvas>();
                if (dailyRewardCanvas != null)
                {
                    dailyRewardOriginalSortingOrder = dailyRewardCanvas.sortingOrder;
                }
            }
            
            // Adjust Canvas sorting order
            UpdateCanvasSortingOrder(dailyRewardCanvas, dailyRewardOriginalSortingOrder, visibility);
            
            // Refresh character & platform visibility based on any popup state
            RefreshCharacterVisibility();
        }
    }

    public void changeSettingsPopupVisibility(bool visibility){
        if(settingPopup!=null){
            settingPopup.SetActive(visibility);
            
            // Ensure we have the Canvas reference
            if (settingsCanvas == null && settingPopup.activeInHierarchy)
            {
                settingsCanvas = settingPopup.GetComponentInParent<Canvas>();
                if (settingsCanvas != null)
                {
                    settingsOriginalSortingOrder = settingsCanvas.sortingOrder;
                }
            }
            
            // Adjust Canvas sorting order
            UpdateCanvasSortingOrder(settingsCanvas, settingsOriginalSortingOrder, visibility);
            
            // Refresh character & platform visibility based on any popup state
            RefreshCharacterVisibility();
        }
    }

}
