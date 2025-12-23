using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class TreasureManager : MonoBehaviour
{
    private string TOTAL_GOLD="TOTAL_GOLD";
    private string TOTAL_GEM="TOTAL_GEM";
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI gemText;

    void Start(){
      showGoldValue();
      showGemValue();
    }

    public void increaseGold(int count){
       int oldValue=PlayerPrefs.GetInt(TOTAL_GOLD);
       PlayerPrefs.SetInt(TOTAL_GOLD,oldValue+count);
       showGoldValue();
    }
    
    public void decreaseGold(int count){
       int oldValue=PlayerPrefs.GetInt(TOTAL_GOLD);
       int newValue=oldValue-count;
       if(newValue<0)
        return;
       PlayerPrefs.SetInt(TOTAL_GOLD,newValue);
       showGoldValue();
    }

    public void increaseGem(int count){
       int oldValue=PlayerPrefs.GetInt(TOTAL_GEM);
       PlayerPrefs.SetInt(TOTAL_GEM,oldValue+count);
       showGemValue();
    }

   

    public void decreaseGem(int count){
       int oldValue=PlayerPrefs.GetInt(TOTAL_GEM);
       int newValue=oldValue-count;
       if(newValue<0)
        return;
       PlayerPrefs.SetInt(TOTAL_GEM,newValue);
       showGemValue();
    }

   private void showGoldValue(){
         int value=PlayerPrefs.GetInt(TOTAL_GOLD);
         goldText.GetComponent<TextMeshProUGUI>().text=value.ToString();
   }

   private void showGemValue(){
         int value=PlayerPrefs.GetInt(TOTAL_GEM);
         gemText.GetComponent<TextMeshProUGUI>().text=value.ToString();
   }
   
}
