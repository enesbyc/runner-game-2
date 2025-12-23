using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private Transform player;
    private Vector3 offset=Vector3.zero;
    public static float x = 0f;
    public static float xold = 0f;
    public Transform crocodile;
    public Transform elephant;
    private string SELECTED_CHARACTER="SELECTED_CHARACTER";


    // Start is called before the first frame update
    void Start()
    {           
        string selectCharacter=PlayerPrefs.GetString(SELECTED_CHARACTER);
         if(selectCharacter=="Crocodile"){
            player=crocodile;
        }else if (selectCharacter=="Elephant"){
            player=elephant;
        }else{
            player=crocodile;
        }
        offset = transform.position - player.position;    
    }

    // Update is called once per frame
    void Update()
    {
        offset = new Vector3(player.position.x, player.position.y + 6, player.position.z - 8);

        if (x != xold)
        {
            changeCameraPosition();
        }
        else {
            transform.position = offset;
        }
        xold = x;
    }

    private void changeCameraPosition()
    {
        transform.position = Vector3.Lerp(transform.position, offset, 1f);
    }
}
