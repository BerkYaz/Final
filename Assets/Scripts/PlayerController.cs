using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.5f;
    public LayerMask groundLayer;

    public Transform attackPoint;
    public float attackRange = 1.2f;
    public int attackDamage = 20;
    public float attackCooldown = 0.5f;
    public float attackDelay = 0.2f;
    public GameObject attackEffect;

    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead;
    public bool isBlocking;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    float moveInput;
    bool isGrounded;
    float nextAttackTime;
    float scaleX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        scaleX = Mathf.Abs(transform.localScale.x);
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        isBlocking = (Input.GetMouseButton(1) || Input.GetKey(KeyCode.LeftShift)) && isGrounded;

        if (sr != null)
        {
            sr.color = isBlocking ? new Color(0.4f, 0.8f, 1f) : Color.white;
        }

        anim.SetBool("IsBlocking", isBlocking);

        if (isBlocking)
        {
            moveInput = 0f;
            anim.SetFloat("Speed", 0f);
            anim.SetBool("IsGrounded", isGrounded);
            return;
        }

        moveInput = Input.GetAxisRaw("Horizontal");

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)) && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }

        if (moveInput > 0)
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-scaleX, transform.localScale.y, transform.localScale.z);

        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("IsGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        if (isDead || isBlocking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Attack()
    {
        anim.SetTrigger("Attack");
        Invoke("DealDamage", attackDelay);
    }

    void DealDamage()
    {
        if (isDead || isBlocking || attackPoint == null) return;

        if (attackEffect != null)
        {
            Instantiate(attackEffect, attackPoint.position, Quaternion.identity);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Boss"))
            {
                BossController boss = hit.GetComponent<BossController>();
                if (boss != null)
                {
                    boss.TakeDamage(attackDamage);
                }
            }
            else if (hit.CompareTag("Minion"))
            {
                MinionController minion = hit.GetComponent<MinionController>();
                if (minion != null)
                {
                    minion.TakeDamage(attackDamage);
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isBlocking) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        if (currentHealth <= 0)
        {
            isDead = true;
            isBlocking = false;
            if (sr != null) sr.color = Color.white;
            CancelInvoke("DealDamage");
            anim.SetTrigger("Dead");
        }
        else
        {
            anim.SetTrigger("Hurt");
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
    }
}