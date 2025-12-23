using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyMaterialController : MonoBehaviour
{

    public float rotateSpeed=0.5f;
    public static AudioSource energySound;
    
    // Travis Game Assets Hit Impact Effects kütüphanesinden hit impact efekti
    private GameObject hitImpactEffect;
    private ParticleSystem[] hitImpactParticleSystems;

    // Start is called before the first frame update
    void Start()
    {
        CreateHitImpactEffect();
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
        // Diğer material'lar için Y ekseni etrafında döndür
        transform.Rotate(0, rotateSpeed * Time.deltaTime * 60f, 0, Space.World);
        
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

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            energySound.Play();
            PlayerManager.increaseEnergy(5);
            
            // Hit impact efektini temizle
            if (hitImpactEffect != null)
            {
                Destroy(hitImpactEffect);
            }
            
            WayController.DeleteMaterial(gameObject);
            Destroy(gameObject);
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
