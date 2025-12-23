using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialController : MonoBehaviour
{

    public float rotateSpeed=0.5f;
    public static AudioSource materialSound;
    
    // Travis Game Assets Hit Impact Effects kütüphanesinden hit impact efekti
    private GameObject hitImpactEffect;
    private ParticleSystem[] hitImpactParticleSystems;
    private float initialZRotation = 0f; // Başlangıç Z rotasyonu
    private static float globalOscillationTime = 0f; // Tüm material'lar için ortak salınım zamanı
    
    // Start is called before the first frame update
    void Start()
    {
        // Glass veya Bottle tag'ı varsa sağa yatık dur
        if (transform.tag == "Glass" || transform.tag == "Bottle")
        {
            // Z ekseni etrafında 15-30 derece sağa yatık
            float tiltAngle = Random.Range(15f, 30f);
            transform.rotation = transform.rotation * Quaternion.Euler(0, 0, tiltAngle);
            initialZRotation = tiltAngle;
        }
        
        // Collider'ı trigger yap (OnTriggerEnter çalışması için)
        SetupColliderAsTrigger();
        CreateHitImpactEffect();
    }
    
    void SetupColliderAsTrigger()
    {
        // Önce MeshCollider'ı kontrol et
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            meshCollider.enabled = true; // Collider'ı enable et
            meshCollider.isTrigger = true;
            // MeshCollider trigger olabilmesi için convex olmalı
            if (!meshCollider.convex)
            {
                meshCollider.convex = true;
            }
        }
        else
        {
            // MeshCollider yoksa diğer collider tiplerini kontrol et
            Collider collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = true; // Collider'ı enable et
                collider.isTrigger = true;
            }
        }
        
        // Script'i de enable et (eğer disabled ise)
        MonoBehaviour script = GetComponent<MaterialController>();
        if (script != null)
        {
            script.enabled = true;
        }
    }
    
    float GetMaterialSize()
    {
        // Renderer'dan bounds al
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Bounds bounds = renderer.bounds;
            // En büyük boyutu al (X, Y, Z arasından)
            return Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        }
        
        // Renderer yoksa Collider'dan dene
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            Bounds bounds = collider.bounds;
            return Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        }
        
        // Hiçbiri yoksa child'larda ara
        Renderer[] childRenderers = GetComponentsInChildren<Renderer>();
        if (childRenderers != null && childRenderers.Length > 0)
        {
            Bounds combinedBounds = childRenderers[0].bounds;
            foreach (var r in childRenderers)
            {
                if (r != null)
                {
                    combinedBounds.Encapsulate(r.bounds);
                }
            }
            return Mathf.Max(combinedBounds.size.x, combinedBounds.size.y, combinedBounds.size.z);
        }
        
        // Hiçbiri bulunamazsa transform scale'ini kullan
        return Mathf.Max(transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }
    
    float GetMaterialHeight()
    {
        // Renderer'dan bounds al
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Bounds bounds = renderer.bounds;
            return bounds.size.y;
        }
        
        // Renderer yoksa Collider'dan dene
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            Bounds bounds = collider.bounds;
            return bounds.size.y;
        }
        
        // Hiçbiri yoksa child'larda ara
        Renderer[] childRenderers = GetComponentsInChildren<Renderer>();
        if (childRenderers != null && childRenderers.Length > 0)
        {
            Bounds combinedBounds = childRenderers[0].bounds;
            foreach (var r in childRenderers)
            {
                if (r != null)
                {
                    combinedBounds.Encapsulate(r.bounds);
                }
            }
            return combinedBounds.size.y;
        }
        
        // Hiçbiri bulunamazsa transform scale'inin Y'sini kullan
        return transform.localScale.y;
    }
    
    Vector3 GetMaterialCenterLocal()
    {
        // Renderer'dan bounds al
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Bounds bounds = renderer.bounds;
            // World space'deki merkezi local space'e çevir
            Vector3 worldCenter = bounds.center;
            return transform.InverseTransformPoint(worldCenter);
        }
        
        // Renderer yoksa Collider'dan dene
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            Bounds bounds = collider.bounds;
            Vector3 worldCenter = bounds.center;
            return transform.InverseTransformPoint(worldCenter);
        }
        
        // Hiçbiri yoksa child'larda ara
        Renderer[] childRenderers = GetComponentsInChildren<Renderer>();
        if (childRenderers != null && childRenderers.Length > 0)
        {
            Bounds combinedBounds = childRenderers[0].bounds;
            foreach (var r in childRenderers)
            {
                if (r != null)
                {
                    combinedBounds.Encapsulate(r.bounds);
                }
            }
            Vector3 worldCenter = combinedBounds.center;
            return transform.InverseTransformPoint(worldCenter);
        }
        
        // Hiçbiri bulunamazsa merkez (0,0,0) döndür
        return Vector3.zero;
    }


    void Update(){
        // Tag kontrolü - Glass tag'li objeler için farklı rotasyon ekseni
        if (transform.tag == "Glass" || transform.tag == "Bottle")
        {
            // Global salınım zamanını güncelle (daha yavaş, sabit hızda, oyun hızından bağımsız)
            globalOscillationTime += Time.deltaTime * 0.3f;
            
            // -20'ye gitsin → 0'a gelsin → +20'ye gitsin → 0'a gelsin (üçgen dalga)
            // PingPong 0 ile 40 arasında gidip gelir, sonra -20 ile +20 arasına çevir
            float pingPongValue = Mathf.PingPong(globalOscillationTime * 0.5f, 40f);
            float oscillationAngle = pingPongValue - 20f; // -20 ile +20 arası
            
            // Başlangıç rotasyonunu koruyarak salınım ekle
            Vector3 currentEuler = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(currentEuler.x, currentEuler.y, initialZRotation + oscillationAngle);
        }
        else
        {
            // Diğer material'lar için Y ekseni etrafında döndür
            transform.Rotate(0, rotateSpeed * Time.deltaTime * 60f, 0, Space.World);
        }
        
        // Hit impact efektini material ile birlikte hareket ettir ve sürekli oynat
        if (hitImpactEffect != null)
        {
            // Material'ın tam ortasında tut
            Vector3 materialCenter = GetMaterialCenterLocal();
            hitImpactEffect.transform.localPosition = materialCenter;
            // Efektin kameraya bakmasını sağla
            if (Camera.main != null)
            {
                hitImpactEffect.transform.LookAt(Camera.main.transform);
                hitImpactEffect.transform.Rotate(0, 180, 0);
            }
            
            // Particle system'lerin sürekli oynatıldığından emin ol
            if (hitImpactParticleSystems != null)
            {
                foreach (var ps in hitImpactParticleSystems)
                {
                    if (ps != null && !ps.isPlaying)
                    {
                        ps.Play();
                    }
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"MaterialController: OnTriggerEnter - Other tag: {other.tag}, Other name: {other.name}, Material tag: {transform.tag}");
        
        if (other.tag == "Player")
        {
            Debug.Log("MaterialController: Player tag matched, destroying material");
            
            if (materialSound != null)
            {
                materialSound.Play();
            }
            
            //PlayerManager.numberOfCoins += 1;
            PlayerManager.increaseCollectedTrashBinMaterial(1);
            
            // Tag kontrolü yap - sadece geçerli material tag'leri için çağır
            if (!string.IsNullOrEmpty(transform.tag) && transform.tag != "Untagged" && 
                PlayerManager.MaterialTypes.Contains(transform.tag))
            {
                PlayerManager.IncreaseCollectedMaterialByType(transform.tag);
            }
            
            // Hit impact efektini temizle
            if (hitImpactEffect != null)
            {
                Destroy(hitImpactEffect);
            }
            
            WayController.DeleteMaterial(gameObject);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"MaterialController: Tag mismatch - Expected 'Player', got '{other.tag}'");
        }
    }
    
    void CreateHitImpactEffect()
    {
        // WayController'dan hit impact efekt prefab'ını al
        WayController wayController = FindObjectOfType<WayController>();
        if (wayController != null && wayController.hitImpactEffectPrefab != null)
        {
            // Material'ın tam ortasını hesapla
            Vector3 materialCenter = GetMaterialCenterLocal();
            
            // Hit impact efektini material'ın tam ortasında oluştur ve parent'la
            hitImpactEffect = Instantiate(wayController.hitImpactEffectPrefab, transform.position, Quaternion.identity);
            hitImpactEffect.transform.SetParent(transform);
            hitImpactEffect.transform.localPosition = materialCenter;
            
            // Tüm particle system'leri bul ve loop moduna al (sürekli oynatmak için)
            hitImpactParticleSystems = hitImpactEffect.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in hitImpactParticleSystems)
            {
                if (ps != null)
                {
                    var main = ps.main;
                    main.loop = true;
                    main.playOnAwake = true;
                    ps.Play();
                }
            }
        }
    }
    
    void OnDestroy()
    {
        // Hit impact efektini temizle
        if (hitImpactEffect != null)
        {
            Destroy(hitImpactEffect);
        }
    }
}
