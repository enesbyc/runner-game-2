using System.Collections.Generic;
using UnityEngine;
namespace GamePlay
{
    public class WayController : MonoBehaviour
    {
        public GameObject[] wayPrefabs;
        public GameObject[] materialPrefabs;
        public GameObject[] barrierPrefabs;
        public Transform[] characters;
        public static List<GameObject> activeMaterials = new List<GameObject>();
        public List<GameObject> energyMaterials = new List<GameObject>();
        public GameObject garbageEmptyPrefab; // Çöp boşaltma noktası prefabı - Unity Inspector'da atanacak
        public AudioSource energySound, garbageEmptySound, trashSound;
        public int buildBridgeFrequence = 8;
        
        public GameObject hitImpactEffectPrefab; // Travis Game Assets Hit Impact Effects kütüphanesinden hit impact efekti - Unity Inspector'da atanacak 
        float zSpawn = 0f;
        float wayLength = 80f;
        int numberOfPrefabs = 3;
        int lastMaterialxPosition = 0;
        int lastUsageMaterialIndex = -1;
        int numberOfTile = 0;
        bool sideBySideObject = false;
        bool garbageEmptySpawned = false; // Çöp boşaltma noktası spawn edildi mi?
        float lastGarbageEmptySpawnZ = 0f; // Son çöp boşaltma noktasının spawn Z pozisyonu
        
        List<GameObject> usableGrounds = new List<GameObject>();
        List<GameObject> usableAmbiances = new List<GameObject>();
        List<GameObject> usableFences = new List<GameObject>();
        List<string> groundTypes = new List<string>();
        List<string> ambianceTypes = new List<string>();
        int lastUsedGroundType = 1;
        int lastUsedAmbianceType = 0;

        Transform playerTransform;
        List<GameObject[]> activeWays = new List<GameObject[]>();
        List<GameObject> activeBarriers = new List<GameObject>();
        public static WayController instance; // Singleton instance
        string SELECTED_CHARACTER = "SELECTED_CHARACTER";

        double characterLastZPosition = 0;


        // Start is called before the first frame update
        void Start()
        {
            instance = this; // Singleton instance'ı set et
            
            groundTypes.Add("Ground-Land");
            groundTypes.Add("Ground-Wood");
            ambianceTypes.Add("Land");
            ambianceTypes.Add("Sea");

            MaterialController.materialSound = trashSound;
            EnergyMaterialController.energySound = energySound;
            GarbageEmptyController.garbageEmptySound = garbageEmptySound;
            
            // Tüm AudioSource'ları durdur ve Play On Awake'ini kapat
            if (trashSound != null)
            {
                trashSound.playOnAwake = false;
                trashSound.Stop();
            }
            if (energySound != null)
            {
                energySound.playOnAwake = false;
                energySound.Stop();
            }
            if (garbageEmptySound != null)
            {
                garbageEmptySound.playOnAwake = false;
                garbageEmptySound.Stop();
            }

            // Null check: materialPrefabs dizisi kontrolü
            if (materialPrefabs == null || materialPrefabs.Length == 0)
            {
                Debug.LogError("WayController: materialPrefabs dizisi Unity Inspector'da atanmamış veya boş! Lütfen material prefablarını atayın.");
                return;
            }

            ChooseCharacter();
            SetUsableWayPrefabs(false);

            for (int i = 0; i < numberOfPrefabs; i++)
            {
                SpawnTile();
            }
        }

        // Update is called once per frame
        void Update()
        {
            SpawnTilePrepare();

            // Çöp kovası %80 dolduğunda spawn et (200 birim sonra)
            if (garbageEmptyPrefab != null && 
                PlayerManager.collectedTrashMaterials >= PlayerManager.trashBinCapacity * 80 / 100)
            {
                float playerZ = playerTransform.position.z;
                
                // Eğer daha önce spawn edildiyse, oyuncu onu geçtiyse tekrar spawn edebilir
                if (garbageEmptySpawned && playerTransform.position.z > lastGarbageEmptySpawnZ + 50f)
                {
                    garbageEmptySpawned = false;
                }
                
                // Henüz spawn edilmediyse veya oyuncu önceki spawn'ı geçtiyse
                if (!garbageEmptySpawned)
                {
                    float spawnZ = playerZ + 200f; // 200 birim sonra
                    int garbageEmptyXPos = GetUniqueRandomNumber(-1, 2, lastMaterialxPosition, 3);
                    
                    // Spawn pozisyonunun önünde veya arkasında engel var mı kontrol et
                    bool hasBarrierNearby = CheckBarrierNearPosition(spawnZ, garbageEmptyXPos);
                    
                    // Eğer engel varsa, pozisyonu biraz daha ileriye veya geriye kaydır
                    int attempts = 0;
                    while (hasBarrierNearby && attempts < 10)
                    {
                        // Pozisyonu biraz değiştir (10-20 birim ileri veya geri)
                        float offset = Random.Range(10f, 20f) * (Random.value > 0.5f ? 1f : -1f);
                        spawnZ = playerZ + 200f + offset;
                        hasBarrierNearby = CheckBarrierNearPosition(spawnZ, garbageEmptyXPos);
                        attempts++;
                    }
                    
                    // Eğer hala engel varsa, daha uzak bir pozisyon dene
                    if (hasBarrierNearby)
                    {
                        spawnZ = playerZ + Random.Range(220f, 250f);
                    }
                    
                    var garbageEmpty = Instantiate(garbageEmptyPrefab, new Vector3(garbageEmptyXPos, 1.2f, spawnZ), garbageEmptyPrefab.transform.rotation);
                    activeMaterials.Add(garbageEmpty);
                    garbageEmptySpawned = true;
                    lastGarbageEmptySpawnZ = spawnZ;
                }
            }

            if (activeMaterials != null && activeMaterials.Count > 0 && activeMaterials[0] != null && playerTransform.position.z - 5 > activeMaterials[0].transform.position.z)
            {
                // Eğer destroy edilen element çöp boşaltma noktasıysa ve çöp hala doluysa, flag'i sıfırla
                GameObject destroyedMaterial = activeMaterials[0];
                if (destroyedMaterial.GetComponent<GarbageEmptyController>() != null && 
                    PlayerManager.collectedTrashMaterials >= PlayerManager.trashBinCapacity * 80 / 100)
                {
                    garbageEmptySpawned = false;
                }
                
                Destroy(destroyedMaterial);
                activeMaterials.RemoveAt(0);
            }

            if (activeBarriers != null && activeBarriers.Count > 0 && activeBarriers[0] != null && playerTransform.position.z - 5 > activeBarriers[0].transform.position.z)
            {
                Destroy(activeBarriers[0]);
                activeBarriers.RemoveAt(0);
            }

            if (playerTransform.position.z > characterLastZPosition + 100)
            {
                characterLastZPosition = (int)(playerTransform.position.z / 100) * 100;
                PlayerManager.decreaseEnergy(5);
            }

            // Çöp kovası boşaltıldığında flag'i sıfırla (tekrar spawn edilebilir)
            if (garbageEmptySpawned && PlayerManager.collectedTrashMaterials == 0)
            {
                garbageEmptySpawned = false;
            }
        }

        // Spawn pozisyonunun yakınında bariyer var mı kontrol et
        bool CheckBarrierNearPosition(float zPos, int xPos)
        {
            float checkDistance = 10f; // 10 birim mesafe içinde bariyer var mı kontrol et
            
            foreach (var barrier in activeBarriers)
            {
                if (barrier == null) continue;
                
                float barrierZ = barrier.transform.position.z;
                float barrierX = barrier.transform.position.x;
                
                // Z ekseninde yakın mı kontrol et
                if (Mathf.Abs(barrierZ - zPos) < checkDistance)
                {
                    // X ekseninde de yakın mı kontrol et (aynı şeritte veya yakın şeritte)
                    if (Mathf.Abs(barrierX - xPos) < 5f)
                    {
                        return true; // Yakında engel var
                    }
                }
            }
            
            return false; // Yakında engel yok
        }


        void SpawnTilePrepare()
        {
            // Null check: activeWays boş veya null ise atla
            if (activeWays == null || activeWays.Count == 0 || activeWays[0] == null || activeWays[0][0] == null)
            {
                return;
            }
            
            if (playerTransform.position.z - wayLength/1.5f > activeWays[0][0].transform.position.z)
            {
                SpawnTile();

                if (activeWays.Count > 3)
                    DeleteWay();
            }
        }

        public void SpawnMaterial()
        {
            // Null check: materialPrefabs dizisi boş veya null ise işlemi durdur
            if (materialPrefabs == null || materialPrefabs.Length == 0)
            {
                Debug.LogError("WayController: materialPrefabs dizisi Unity Inspector'da atanmamış veya boş! Lütfen material prefablarını atayın.");
                return;
            }

            int xPos = GetUniqueRandomNumber(-1, 2, lastMaterialxPosition, 3);
            lastMaterialxPosition = xPos;
            float zPos = zSpawn;
            float zPosBarrier = zSpawn;
            float energyMaterialZPos = zPos; // Energy material'lar için Z pozisyonu

            int materialCount = GetUniqueRandomNumber(3, 5, null, 1);
            int xPosBarrier = GetUniqueRandomNumber(-1, 2, xPos, 3);
            
            // Köprü kontrolü: Eğer bu tile bir köprü ise engel spawn etme
            bool isBridgeTile = (numberOfTile % buildBridgeFrequence == 0 && numberOfTile != 0);
            
            // Null check: Seçilen prefab null ise geçerli bir prefab bul
            GameObject selectedMaterialPrefab = null;
            int randomMaterial = 0;
            
            if (materialPrefabs.Length == 1)
            {
                // Sadece 1 prefab varsa, lastUsageMaterialIndex kontrolü yapmadan direkt kullan
                randomMaterial = 0;
                selectedMaterialPrefab = materialPrefabs[0];
            }
            else
            {
                randomMaterial = GetUniqueRandomNumber(0, materialPrefabs.Length, lastUsageMaterialIndex, 1);
                selectedMaterialPrefab = materialPrefabs[randomMaterial];
            }
            
            // Eğer seçilen prefab null ise, null olmayan ilk prefab'ı bul
            if (selectedMaterialPrefab == null)
            {
                Debug.LogWarning($"WayController: materialPrefabs[{randomMaterial}] null! Geçerli bir prefab aranıyor...");
                for (int i = 0; i < materialPrefabs.Length; i++)
                {
                    if (materialPrefabs[i] != null)
                    {
                        selectedMaterialPrefab = materialPrefabs[i];
                        randomMaterial = i;
                        break;
                    }
                }
                // Hala null ise işlemi durdur
                if (selectedMaterialPrefab == null)
                {
                    Debug.LogError("WayController: materialPrefabs dizisinde geçerli prefab bulunamadı!");
                    return;
                }
            }
            
            lastUsageMaterialIndex = randomMaterial;
            
            // Null check: barrierPrefabs dizisi boş veya null ise barrier spawn etme
            // Köprü tile'ında engel spawn etme
            int randomBarrier = 0;
            bool canSpawnBarrier = (barrierPrefabs != null && barrierPrefabs.Length > 0) && !isBridgeTile;
            if (canSpawnBarrier)
            {
                randomBarrier = GetUniqueRandomNumber(0, barrierPrefabs.Length, null, 1);
                // Barrier prefab null kontrolü
                if (barrierPrefabs[randomBarrier] == null)
                {
                    canSpawnBarrier = false;
                    Debug.LogWarning($"WayController: barrierPrefabs[{randomBarrier}] null! Barrier spawn edilemedi.");
                }
            }

            int doubleBarrier = GetRandomBooleanValue();

            // SpawnMaterial'dan çöp boşaltma noktası spawn mantığını kaldırdık, Update()'de yapılıyor

            // Önce tüm material'ları spawn et
            for(int i = 0 ; i < materialCount ; i++){
              var obj = Instantiate(selectedMaterialPrefab, new Vector3(xPos,1.2f,zPos), selectedMaterialPrefab.transform.rotation);
              activeMaterials.Add(obj);
              zPos+=5;
            }

            // Son material'ın Z pozisyonunu kaydet (tüm material'lar spawn edildikten sonra)
            float lastMaterialZPos = zPos - 5; // Son material'ın pozisyonu

            if(canSpawnBarrier)
            {
                if(doubleBarrier==0){
                     var barrier = Instantiate(barrierPrefabs[randomBarrier],new Vector3(xPosBarrier,1f,zPosBarrier),barrierPrefabs[randomBarrier].transform.rotation);
                     activeBarriers.Add(barrier);
                }else{
                     var barrier = Instantiate(barrierPrefabs[randomBarrier],new Vector3(0-lastMaterialxPosition-xPosBarrier,1f,zPosBarrier),barrierPrefabs[randomBarrier].transform.rotation);
                     var barrier2 = Instantiate(barrierPrefabs[randomBarrier],new Vector3(0-lastMaterialxPosition-xPosBarrier,1f,zPosBarrier),barrierPrefabs[randomBarrier].transform.rotation);
                     activeBarriers.Add(barrier);
                     activeBarriers.Add(barrier2);
                }

                int barrierAfterLastGold=GetRandomBooleanValue();
                if(barrierAfterLastGold==1){
                     var barrier=Instantiate(barrierPrefabs[randomBarrier],new Vector3(xPos,1f,zPos),barrierPrefabs[randomBarrier].transform.rotation);
                     activeBarriers.Add(barrier);
                     // Barrier varsa son material pozisyonunu güncelle
                     lastMaterialZPos = zPos;
                }
            }

            // Enerji %80'in altına düştüğünde energy material spawn et (HER ZAMAN sonrasına)
            if(PlayerManager.energy <= 80){
                int addEnergyMaterial=GetRandomBooleanValue();
                if(addEnergyMaterial==1){
                    // Null check: energyMaterials dizisi boş veya null ise atla
                    if (energyMaterials == null || energyMaterials.Count == 0)
                    {
                        return;
                    }
                    
                    // Energy material pozisyonunu ayarla - HER ZAMAN son material'dan sonra
                    float currentEnergyZPos = lastMaterialZPos + 5; // Son material'dan 5 birim sonra
                    
                    int energyMaterialCount=GetUniqueRandomNumber(1,3,null,1);
                    for(int i = 0 ; i < energyMaterialCount ; i++){
                        int randomEnergyMaterial = GetUniqueRandomNumber(0, energyMaterials.Count, null, 1);
                        
                        // Null check: Seçilen energy material prefab null ise atla
                        if (energyMaterials[randomEnergyMaterial] == null)
                        {
                            Debug.LogWarning($"WayController: energyMaterials[{randomEnergyMaterial}] null! Atlanıyor...");
                            continue;
                        }
                        
                        var obj = Instantiate(energyMaterials[randomEnergyMaterial],new Vector3(xPos,1f,currentEnergyZPos),energyMaterials[randomEnergyMaterial].transform.rotation);
                        activeMaterials.Add(obj);
                        currentEnergyZPos+=5;
                    }

                }
            }

        }

        static int GetUniqueRandomNumber(int start, int end, int? lastValue, int multiple)
        {
            // Güvenlik kontrolü: start >= end ise hata
            if (start >= end)
            {
                Debug.LogError($"WayController: GetUniqueRandomNumber - Geçersiz aralık: start({start}) >= end({end})");
                return start * multiple;
            }

            int randomNumber = Random.Range(start, end) * multiple;
            int attempts = 0;
            int maxAttempts = 100; // Sonsuz döngüyü önlemek için maksimum deneme sayısı
            
            while (lastValue != null && lastValue == randomNumber && attempts < maxAttempts)
            {
                randomNumber = Random.Range(start, end) * multiple;
                attempts++;
            }
            
            // Eğer hala aynı değer ise (dizi çok küçükse), farklı bir değer döndür
            if (lastValue != null && lastValue == randomNumber && end - start > 1)
            {
                // Son değerden farklı bir sayı seç
                randomNumber = ((lastValue.Value / multiple + 1) % (end - start) + start) * multiple;
            }
            
            return randomNumber;
        }

        public void SpawnTile()
        {
            var gameObjectArr = new GameObject[4];
            if (numberOfTile % buildBridgeFrequence == 0 && numberOfTile != 0)
            {
                if (CheckArraysLength())
                {
                    SetUsableWayPrefabs(true);
                    gameObjectArr = CreateFullWayGameObject();
                }
                SetUsableWayPrefabs(false);
            }
            else
            {
                if (PlayerManager.collectedTrashMaterials > PlayerManager.trashBinCapacity * 200 / 100)
                {
                    if (usableAmbiances.Count > 0)
                    {
                        //int selectedPrefabWithGarbage = GetUniqueRandomNumber(0, usableAmbiances.Count, null, 1);

                        gameObjectArr = CreateFullWayGameObject();
                    }
                }
                else
                {
                    if (CheckArraysLength())
                    {
                        gameObjectArr = CreateFullWayGameObject();
                    }

                }
            }

            zSpawn += wayLength;
            numberOfTile += 1;
            if (gameObjectArr[0] !=null)
            {
                activeWays.Add(gameObjectArr);
            }
            if (numberOfTile!=5)
            {
                SpawnMaterial();
            }
        }
        
        GameObject CreateGameObject(GameObject gameObjectForCreate)
        {
            float objX = 0f;
            var transformComponent = transform;
            var transformPosition = transformComponent.forward * zSpawn;
            if (sideBySideObject)
            {
                objX = 112f;
                sideBySideObject = false;
            }
            var newGameObject = Instantiate(gameObjectForCreate, transformPosition, transformComponent.rotation);
            newGameObject.transform.position = new Vector3(objX, 0f, newGameObject.transform.position.z);
            return newGameObject;

        }

        GameObject CreateGameObjectWithRotation(GameObject gameObjectForCreate)
        {
            var rotation = new Quaternion(0f, 180f, 0f, 0f);
            var newGameObject = Instantiate(gameObjectForCreate, transform.forward * zSpawn, rotation);

            newGameObject.transform.position = new Vector3(0f, 0f, newGameObject.transform.position.z);
            return newGameObject;

        }

        GameObject[] CreateFullWayGameObject()
        {
            var gameObjectArr = new GameObject[4]; // 0: Ground 1: Fence 2: Left-Ambiance 3: Right Ambiance
            
            // Null check: usable listeler boş ise null döndür
            if (usableGrounds == null || usableGrounds.Count == 0 || 
                usableFences == null || usableFences.Count == 0 || 
                usableAmbiances == null || usableAmbiances.Count == 0)
            {
                Debug.LogWarning("WayController: CreateFullWayGameObject - Usable listeler boş!");
                return gameObjectArr;
            }
            
            int prefabForGround = GetUniqueRandomNumber(0, usableGrounds.Count, null, 1);
            int prefabForFence = GetUniqueRandomNumber(0, usableFences.Count, null, 1);
            int prefabForAmbiance = GetUniqueRandomNumber(0, usableAmbiances.Count, null, 1);

            // Null check: Seçilen prefablar null ise atla
            if (usableGrounds[prefabForGround] == null || usableFences[prefabForFence] == null || usableAmbiances[prefabForAmbiance] == null)
            {
                Debug.LogWarning("WayController: CreateFullWayGameObject - Seçilen prefablar null!");
                return gameObjectArr;
            }

            gameObjectArr[0] = CreateGameObject(usableGrounds[prefabForGround]);
            gameObjectArr[1] = CreateGameObject(usableFences[prefabForFence]);
            gameObjectArr[2] = CreateGameObject(usableAmbiances[prefabForAmbiance]);
            if (usableAmbiances[prefabForAmbiance].tag.Equals("Land-Bridge"))
            {
                sideBySideObject = true;
                gameObjectArr[3] = CreateGameObject(usableAmbiances[prefabForAmbiance]);
            }
            else
            {
                gameObjectArr[3] = CreateGameObjectWithRotation(usableAmbiances[prefabForAmbiance]);
            }

            return gameObjectArr;

        }


        void SetUsableWayPrefabs(bool isForBridge)
        {
            // Null check: wayPrefabs boş veya null ise atla
            if (wayPrefabs == null || wayPrefabs.Length == 0)
            {
                Debug.LogWarning("WayController: SetUsableWayPrefabs - wayPrefabs dizisi boş veya null!");
                return;
            }
            
            if (isForBridge)
            {
                foreach (var way in wayPrefabs)
                {
                    // Null check: way null ise atla
                    if (way == null) continue;
                    
                    if (lastUsedAmbianceType == 0 && way.tag.Equals("Land-Bridge"))
                    {
                        usableAmbiances = new List<GameObject>{way};
                    }

                    if (way.tag.Equals("Fence-Bridge"))
                    {
                        usableFences = new List<GameObject>{way};
                    }
                }
            }
            else
            {
                SetAvailableAllWayPrefabs();
            }
        }

        void SetAvailableAllWayPrefabs()
        {
            usableGrounds = new List<GameObject>();
            usableAmbiances = new List<GameObject>();
            usableFences = new List<GameObject>();

            // Null check: wayPrefabs boş veya null ise atla
            if (wayPrefabs == null || wayPrefabs.Length == 0)
            {
                Debug.LogWarning("WayController: SetAvailableAllWayPrefabs - wayPrefabs dizisi boş veya null!");
                return;
            }

            lastUsedAmbianceType = GetUniqueRandomNumber(0, ambianceTypes.Count, null, 1);
            lastUsedGroundType = GetUniqueRandomNumber(0, groundTypes.Count, lastUsedGroundType, 1);

            foreach (var way in wayPrefabs)
            {
                // Null check: way null ise atla
                if (way == null) continue;
                
                if (way.tag.Equals(groundTypes[lastUsedGroundType]))
                {
                    usableGrounds.Add(way);
                }
                if (way.tag.Equals(ambianceTypes[lastUsedAmbianceType]))
                {
                    usableAmbiances.Add(way);
                }
                if (way.tag.Equals(ambianceTypes[lastUsedAmbianceType] + "-Fence"))
                {
                    usableFences.Add(way);
                }
            }
        }

        void ChooseCharacter()
        {
            // Null check: characters dizisi boş veya null ise hata
            if (characters == null || characters.Length == 0)
            {
                Debug.LogError("WayController: ChooseCharacter - characters dizisi boş veya null!");
                return;
            }
            
            string selectedCharacter = PlayerPrefs.GetString(SELECTED_CHARACTER);
            foreach (var character in characters)
            {
                // Null check: character null ise atla
                if (character == null) continue;
                
                CharacterInfo charInfo = character.GetComponent<CharacterInfo>();
                if (charInfo != null && charInfo.CharacterType.Equals(selectedCharacter))
                {
                    playerTransform = character;
                    break;
                }
            }
            if (playerTransform == null)
            {
                // İlk geçerli character'ı seç
                foreach (var character in characters)
                {
                    if (character != null)
                    {
                        playerTransform = character;
                        break;
                    }
                }
            }
            
            if (playerTransform != null)
            {
                CameraFollow.Target = playerTransform;
            }
            else
            {
                Debug.LogError("WayController: ChooseCharacter - Geçerli character bulunamadı!");
            }
        }

        void DeleteWay()
        {
            // Null check: activeWays boş veya null ise atla
            if (activeWays == null || activeWays.Count == 0 || activeWays[0] == null)
            {
                return;
            }
            
            foreach (var usedPrefs in activeWays[0])
            {
                if (usedPrefs != null)
                {
                    Destroy(usedPrefs);
                }
            }
            activeWays.RemoveAt(0);
        }

        public static void DeleteMaterial(GameObject gameObject)
        {
            activeMaterials.Remove(gameObject);
        }

        bool CheckArraysLength()
        {
            return usableFences.Count > 0 && usableAmbiances.Count > 0 && usableGrounds.Count > 0;
        }

        static int GetRandomBooleanValue()
        {
            return GetUniqueRandomNumber(0, 2, null, 1);
        }
        
        // Continue için: Belirli bir pozisyonun 40 birim alanındaki engelleri temizle
        public static void ClearBarriersInArea(Vector3 position, float radius = 40f)
        {
            if (instance == null || instance.activeBarriers == null)
            {
                return;
            }
            
            // Geriye doğru iterate et ki RemoveAt ile sorun olmasın
            for (int i = instance.activeBarriers.Count - 1; i >= 0; i--)
            {
                GameObject barrier = instance.activeBarriers[i];
                if (barrier == null)
                {
                    instance.activeBarriers.RemoveAt(i);
                    continue;
                }
                
                float distance = Mathf.Abs(barrier.transform.position.z - position.z);
                if (distance <= radius)
                {
                    Destroy(barrier);
                    instance.activeBarriers.RemoveAt(i);
                }
            }
        }
    }
}
