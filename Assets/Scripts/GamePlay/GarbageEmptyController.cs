using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarbageEmptyController : MonoBehaviour
{

    public float rotateSpeed=0.5f;
    public static AudioSource garbageEmptySound;

    void Update(){
       // transform.Rotate( 0 , rotateSpeed , 0 , Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        garbageEmptySound.Play();
        if (other.tag == "Player")
        {
            PlayerManager.emptyingTrashBin();
            //WayController.DeleteMaterial(gameObject);
            Destroy(gameObject);
        }
    } 

    
}
