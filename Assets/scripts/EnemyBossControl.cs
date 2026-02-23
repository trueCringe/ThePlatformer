using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBossControl : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public Transform enemyBase;
    public GameObject wall;
    private Animator animator;
    private SpriteRenderer spRenderer;
    public Slider bossBar;
    public float speed = 2f;
    public float wallSpeed = 3.5f;
    public int maxEnemyHp = 15;
    private int enemyHp;
    public bool isDead;
    void Start()
    {
        transform.position = p1.position;
        spRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyHp = maxEnemyHp;
        bossBar.maxValue = maxEnemyHp;
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyHp < 2)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemyBase.position, speed * 1.5f * Time.deltaTime);
        }
        else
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
        if (isDead == true && wall != null)
        {
            wall.transform.Translate(Vector3.up * wallSpeed * Time.deltaTime);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        if (collision.gameObject.CompareTag("Player"))
        {
            enemyHp--;
            enemyHp = Mathf.Clamp(enemyHp, 0, maxEnemyHp);
            bossBar.value = enemyHp;
            if (enemyHp <= 0)
            {
                animator.SetTrigger("DEATH");
                Destroy(gameObject, 12f);
                speed = 0;
                isDead = true;
                if (wall != null)
                {
                    Destroy(wall, 10f);
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bossHealUp"))
        {
            enemyHp = maxEnemyHp;
            Debug.LogWarning("enemy heald up" + enemyHp);
            bossBar.value = enemyHp;
        }
        if (collision.gameObject.CompareTag("Player"))
        {

        }
    }
}
