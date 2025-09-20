using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    public float speed = 5f;
   

    public Image healthBar;
    public float healthAmount = 100f;

    private int facingDirection = 1;

    private bool isAttacking1 = false;
    private bool isAttacking2 = false;
    private bool isAttacking3 = false;

    public Transform attackPos;
    public float attackRange;
    public LayerMask whatIsEnemies;
    public int damage;

    //Animator
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (healthAmount <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene("GameScene");
        }

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
            StartCoroutine(PlayerAttack1());
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(PlayerAttack2());
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            StartCoroutine(PlayerAttack3());
        }
    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (horizontal > 0 && transform.localScale.x < 0 ||
            horizontal < 0 && transform.localScale.x > 0)
        {
            Flip();
        }

        animator.SetFloat("horizontal", Mathf.Abs(horizontal));
        animator.SetFloat("vertical", Mathf.Abs(vertical));
        animator.SetBool("isAttacking1", isAttacking1);
        animator.SetBool("isAttacking2", isAttacking2);
        animator.SetBool("isAttacking3", isAttacking3);

        rb.linearVelocity = new Vector2(horizontal, vertical) * speed;
    }

    void Attack()
    {
        Collider2D[] enemiesToDamage = Physics2D.OverlapCircleAll(attackPos.position, attackRange, whatIsEnemies);
        
        if (enemiesToDamage.Length > 0)
        {
            Debug.Log($"Found {enemiesToDamage.Length} enemies in range");
            
            foreach (Collider2D enemyCollider in enemiesToDamage)
            {
                Enemy enemy = enemyCollider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
                else
                {
                    Debug.LogWarning("Found collider on enemy layer but no Enemy component attached!");
                }
            }
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    IEnumerator PlayerAttack1()
    {
        isAttacking1 = true;
        yield return new WaitForSeconds(0.5f);
        isAttacking1 = false;
    }

    IEnumerator PlayerAttack2()
    {
        isAttacking2 = true;
        yield return new WaitForSeconds(0.5f);
        isAttacking2 = false;
    }

    IEnumerator PlayerAttack3()
    {
        isAttacking3 = true;
        yield return new WaitForSeconds(0.5f);
        isAttacking3 = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos.position, attackRange);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            healthAmount -= 10;
            healthBar.fillAmount = healthAmount / 100f;
        }
    }
}
