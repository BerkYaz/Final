using UnityEngine;

public class BossController : MonoBehaviour
{
    public Transform player;
    public Transform firePoint;
    public GameObject projectilePrefab;
    public GameObject attackEffect;
    public GameObject minionPrefab;
    public float attackInterval = 4f;
    public float phase2AttackInterval = 2.5f;
    public float phase2ProjectileSpeed = 11f;
    public float shootDelay = 0.4f;

    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead;
    public bool isPhase2;

    Animator anim;
    SpriteRenderer sr;
    PlayerController playerScript;
    float timer;
    float scaleX;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        scaleX = Mathf.Abs(transform.localScale.x);
        currentHealth = maxHealth;
        timer = attackInterval;

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (isDead || player == null) return;
        if (playerScript != null && playerScript.isDead) return;

        if (player.position.x < transform.position.x)
            transform.localScale = new Vector3(-scaleX, transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            anim.SetTrigger("Attack");
            Invoke("Shoot", shootDelay);
            timer = attackInterval;
        }
    }

    void Shoot()
    {
        if (isDead || player == null) return;
        if (playerScript != null && playerScript.isDead) return;

        if (attackEffect != null)
        {
            Instantiate(attackEffect, firePoint.position, Quaternion.identity);
        }

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile proj = bullet.GetComponent<Projectile>();
        if (isPhase2)
        {
            proj.speed = phase2ProjectileSpeed;
        }
        Vector2 dir = player.position.x < transform.position.x ? Vector2.left : Vector2.right;
        proj.SetDirection(dir);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        if (currentHealth <= 0)
        {
            if (!isPhase2)
            {
                EnterPhase2();
            }
            else
            {
                isDead = true;
                CancelInvoke("Shoot");
                anim.SetTrigger("Dead");
            }
        }
        else
        {
            anim.SetTrigger("Hurt");
        }
    }

    void EnterPhase2()
    {
        isPhase2 = true;
        currentHealth = maxHealth;
        attackInterval = phase2AttackInterval;
        timer = 1f;

        if (sr != null)
        {
            sr.color = new Color(1f, 0.35f, 0.35f);
        }

        scaleX *= 1.1f;
        transform.localScale = new Vector3(transform.localScale.x > 0 ? scaleX : -scaleX, transform.localScale.y * 1.1f, transform.localScale.z);

        if (attackEffect != null)
        {
            Instantiate(attackEffect, transform.position, Quaternion.identity);
        }

        if (minionPrefab != null)
        {
            Instantiate(minionPrefab, firePoint.position, Quaternion.identity);
        }

        anim.SetTrigger("Attack");
    }
}