using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    public Slider slider;
    public Text loadingText;

    private void Start(){
        
        StartCoroutine(loadYourAsyncScene());
    }

    //IEnumerator methods are used in async methods and must return a value.
    IEnumerator loadYourAsyncScene()
    {
        yield return new WaitForSeconds(6);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Menu");

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            float progress = asyncLoad.progress;
            if (progress >= 0.9f)
            {
                asyncLoad.allowSceneActivation = true;
            } 

            Debug.Log(progress);
            slider.value = progress;
            //loadingText.text = progress * 100f + "%";
            yield return null;
        }
    }
}
