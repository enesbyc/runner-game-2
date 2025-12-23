using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Scripts.CharacterSelection
{
    public class CharacterManager : SingletonBase<CharacterManager>
    {

        private string SELECTED_CHARACTER="SELECTED_CHARACTER";

        public CharacterInfo[] Characters;

        public GameObject SpawnPoint;

        private int currentIndex = 0;

        private CharacterInfo _currentCharacterType = null;

        private CharacterInfo _currentCharacter = null;

        protected override void Init()
        {
            Persist = true;
            base.Init();
        }

        public void Start()
        {
            if (SpawnPoint != null)
            {
                string selectCharacter=PlayerPrefs.GetString(SELECTED_CHARACTER);
                for(int i = 0 ; i<Characters.Length ; i ++ ){
                    if(Characters[i].CharacterType==selectCharacter){
                        currentIndex=i;
                        break;
                    }
                }
                SetCurrentCharacterType(currentIndex);
            }
        }

        public void nextCharacter(){
            if(currentIndex==Characters.Length-1)
             {
                return;
             }
             SetCurrentCharacterType(currentIndex+1);
        }

        public void previousCharacter(){
            if(currentIndex==0)
             {
                return;
             }
             SetCurrentCharacterType(currentIndex-1);
        }

        public void SetCurrentCharacterType(int index)
        {
            if(_currentCharacterType != null)
            {
                Destroy(_currentCharacterType.gameObject);
            }

            CharacterInfo character = Characters[index];
            _currentCharacterType = Instantiate<CharacterInfo>(character, 
                SpawnPoint.transform.position , Quaternion.Euler(0,180,0));
            currentIndex = index;
        }

        public void SetCurrentCharacterType(string name)
        {
            int idx = 0;
            foreach(CharacterInfo characterInfo in Characters)
            {
                if (characterInfo.CharacterType.Equals(name, System.StringComparison.InvariantCultureIgnoreCase))
                {
                    SetCurrentCharacterType(idx);
                    break;
                }
                idx++;
            }
        }

        public CharacterInfo GetCurrentCharacter()
        {
            return _currentCharacter;
        }

        public CharacterInfo GetCurrentCharacterType()
        {
            return _currentCharacterType;
        }

        public void SetCharacterVisibility(bool visible)
        {
            if (_currentCharacterType != null)
            {
                _currentCharacterType.gameObject.SetActive(visible);
            }
        }

        public void selectCharacter(){
            CharacterInfo character = Characters[currentIndex];
            PlayerPrefs.SetString(SELECTED_CHARACTER,character.CharacterType);
        }

    }   
}
