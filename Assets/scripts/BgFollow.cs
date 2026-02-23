using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgFollow : MonoBehaviour
{
    public Transform cameraTransform;
    public float prEfect = 0.7f;
    private float width;
    private float startPozX;
    void Start()
    {
        startPozX = transform.position.x;
        width = GetComponent<SpriteRenderer>().bounds.size.x;
        Debug.Log("width=" + width);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float temp = cameraTransform.position.x * (1 - prEfect);
        float dist = cameraTransform.position.x * prEfect;
        transform.position = new Vector3(startPozX + dist, transform.position.y, transform.position.z);
        if (temp > startPozX + width)
        {
            startPozX += width;
        }
        else if(temp < startPozX - width)
        {
            startPozX -= width;
        }
    }
}
