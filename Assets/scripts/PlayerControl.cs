using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float speed = 4f;
    public float vSpeed = 2.5f;
    public float jumpPower = 5f;
    public float dashPower = 1000f;
    public float dashCD = 2f;
    public float minY = -5;
    private bool canDash;
    private bool isGrounded;
    private bool onLader = false;
    private float horizontal, vertical;
    private Rigidbody2D rgb;
    private SpriteRenderer spRenderer;
    public Transform groundChecker;
    public GameManager gameManager;
    private Animator animator;
    void Start()
    {
        spRenderer = GetComponent<SpriteRenderer>();
        canDash = true;
        onLader = false;
        rgb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        CheckGround();
        CheckFall();
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        Climbing();
        if (horizontal == 0)
        {
            animator.SetBool("walk", false);
        }
        else
        {
            animator.SetBool("walk", true);
        }
        // transform.Translate(Vector2.right * horizontal * Time.deltaTime * speed);
        if (Input.GetKeyDown(KeyCode.W) && isGrounded == true && onLader==false)
        {
            animator.SetBool("inAir", true);
            Jump();
            isGrounded = false;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded == true && onLader == false)
        {
            animator.SetBool("inAir", true);
            Jump();
            isGrounded = false;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isGrounded == true && onLader == false)
        {
            animator.SetBool("inAir", true);
            Jump();
            isGrounded = false;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (canDash == true)
            {
                if (horizontal > 0)
                {
                    RightDash();
                    StartCoroutine(DashReload());
                }
                if (horizontal < 0)
                {
                    LeftDash();
                    StartCoroutine(DashReload());
                }
            }
        }
    }
    private void FixedUpdate()
    {
        rgb.velocity = new Vector2(horizontal * speed, rgb.velocity.y);
        Flip();
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (canDash == true)
            {
                if (horizontal > 0)
                {
                    RightDash();
                    StartCoroutine(DashReload());
                }
                if (horizontal < 0)
                {
                    LeftDash();
                    StartCoroutine(DashReload());
                }
            }
        }
    }
    void Flip()
    {
        if (horizontal > 0)
        {
            spRenderer.flipX = true;
        }
        if (horizontal < 0)
        {
            spRenderer.flipX = false;
        }
    }
    public void Jump()
    {
        CheckGround();
        if (isGrounded)
        {
            rgb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        }
    }
    public void RightDash()
    {
        rgb.AddForce(Vector2.right * dashPower, ForceMode2D.Impulse);
        canDash = false;
    }
    public void LeftDash()
    {
        rgb.AddForce(Vector2.left * dashPower, ForceMode2D.Impulse);
        canDash = false;
    }
    IEnumerator DashReload()
    {
        yield return new WaitForSeconds(dashCD);
        canDash = true;
    }
    private void CheckGround()
    {
        Collider2D[] coliders = Physics2D.OverlapCircleAll(groundChecker.position, 0.2f);
        isGrounded = coliders.Length > 1;
        animator.SetBool("inAir", false);
    }
    private void CheckFall()
    {
        if (transform.position.y < minY)
        {
            gameManager.Restart();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("coin"))
        {
            gameManager.CoinCount();
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("door"))
        {
            gameManager.NextLvl();
        }
        if (other.gameObject.CompareTag("enemy"))
        {
            gameManager.HpCount(-1);
        }
        if (other.gameObject.CompareTag("boss1"))
        {
            gameManager.HpCount(-1);
            if (horizontal > 0)
            {
                RightDash();
            }
            if (horizontal < 0)
            {
                LeftDash();
            }
            Jump();
        }
        if (other.gameObject.CompareTag("healUp"))
        {
            if (gameManager.hp < gameManager.maxHp)
            {
                Debug.LogWarning("heaaal up");
                gameManager.HpCount(1);
                Destroy(other.gameObject);
            }
        }
        if (other.gameObject.CompareTag("lader"))
        {
            Debug.Log("lader");
            onLader = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("lader"))
        {
            onLader= false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("spikes"))
        {
            Debug.Log("damage");
            gameManager.HpCount(-1);
        }
        if (collision.gameObject.CompareTag("JP"))
        {
            Animator animatorJP = collision.gameObject.GetComponent<Animator>();
            animatorJP.SetBool("off", false);
            StartCoroutine(JumpPause(animatorJP));
        }
        if (collision.gameObject.CompareTag("enemy"))
        {
            Animator enemyAnimator = collision.gameObject.GetComponent<Animator>();
            EnemyPatrol enemyPatrol = collision.gameObject.GetComponent<EnemyPatrol>();
            enemyPatrol.isDead = true;
            if (enemyAnimator != null)
            {
                enemyAnimator.SetTrigger("DEATH");
            }
            Destroy(collision.gameObject, 1f);
            jumpPower = 7f;
            Jump();
            jumpPower = 5.2f;
        }
        if (collision.gameObject.CompareTag("boss1"))
        {
            jumpPower = 7f;
            Jump();
            jumpPower = 5.2f;
        }
    }
    IEnumerator JumpPause(Animator animatorJP)
    {
        yield return new WaitForSeconds(1);
        animatorJP.SetBool("off", true);
    }
    void Climbing()
    {
        if (onLader == true)
        {
            rgb.bodyType =RigidbodyType2D.Kinematic;
            rgb.gravityScale = 0f;
            rgb.velocity = new Vector2(rgb.velocity.x, vSpeed * vertical);
        }
        else
        {
            rgb.bodyType = RigidbodyType2D.Dynamic;
            rgb.gravityScale = 1f;
        }
    }
}
