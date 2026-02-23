using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public Transform p1;
    public Transform p2;
    private SpriteRenderer spRenderer;
    public bool isDead = false;
    void Start()
    {
        transform.position = p1.position;
        spRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false)
        {
            transform.position = Vector3.MoveTowards(transform.position, p2.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, p2.position) < 0.1f)
            {
                Transform temp = p2;
                p2 = p1;
                p1 = temp;
                spRenderer.flipX = !spRenderer.flipX;
            }
        }
    }
}