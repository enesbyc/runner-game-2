using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static Transform Target;
    Vector3 Offset;
    float y;

    public float Speedfollow = 10f;

    // Start is called before the first frame update
    void Start()
    {
        Offset = transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 followPos = Target.position + Offset;
        RaycastHit hit;
        if (Physics.Raycast(Target.position,Vector3.down,out hit,2.5f))
        {
            y = Mathf.Lerp(y,hit.point.y,Time.deltaTime*Speedfollow);
        }
        else
        {
            y = Mathf.Lerp(y, Target.position.y, Time.deltaTime * Speedfollow);
        }
        followPos.y = Offset.y + y;
        transform.position = followPos;
    }
}
