using UnityEngine;

public class MinionController : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float attackRange = 2.5f;
    public float attackInterval = 1.8f;
    public int attackDamage = 10;
    public int healOnDeath = 10;
    public int maxHealth = 40;
    public int currentHealth;
    public bool isDead;

    Transform player;
    PlayerController playerScript;
    Rigidbody2D rb;
    Animator anim;
    float timer;
    float scaleX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        scaleX = Mathf.Abs(transform.localScale.x);
        currentHealth = maxHealth;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerScript = p.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (isDead || player == null) return;
        if (playerScript != null && playerScript.isDead)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        if (player.position.x < transform.position.x)
            transform.localScale = new Vector3(-scaleX, transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);

        float dist = Mathf.Abs(player.position.x - transform.position.x);

        if (dist > attackRange)
        {
            float dir = player.position.x < transform.position.x ? -1f : 1f;
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                anim.SetTrigger("Attack");
                Invoke("DealDamage", 0.35f);
                timer = attackInterval;
            }
        }
    }

    void DealDamage()
    {
        if (isDead || player == null || playerScript == null || playerScript.isDead) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= attackRange + 1f)
        {
            playerScript.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        if (currentHealth <= 0)
        {
            isDead = true;
            CancelInvoke("DealDamage");
            if (playerScript != null)
            {
                playerScript.Heal(healOnDeath);
            }
            rb.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = false;
            rb.bodyType = RigidbodyType2D.Kinematic;
            anim.SetTrigger("Dead");
            Destroy(gameObject, 1.2f);
        }
        else
        {
            anim.SetTrigger("Hurt");
        }
    }
}