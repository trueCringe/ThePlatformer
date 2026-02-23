using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFolow : MonoBehaviour
{
    public Transform player;
    public float camSpeed = 3.5f;
    void Start()
    {
        transform.position = new Vector3(player.position.x,player.position.y,transform.position.z);
    }
    void Update()
    {
        Vector3 newPosition = player.position;
        newPosition.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position,newPosition,camSpeed*Time.deltaTime);
    }
}
