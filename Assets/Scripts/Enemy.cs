using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float movespeed = 2f;
    public int coinreward = 1;
    public int damageToBase = 1;
    private float slowTimer = 0f;
    private float slowMultiplier = 1f;

    [Header("Player Attack Settings")]
    public int damageToPlayer = 1;
    public float attackCooldown = 1f;
    private float lastAttackTime;

    private float knockbackForce = 1f;

    [Header("Loot & Visuals")]
    public GameObject coinPrefab;

    private Transform target;
    private Rigidbody2D rb;

    private Vector2 knockbackVelocity;
    private float knockbackTimer = 0f;


    private Health health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
        {

            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {

            health.OnDeath -= HandleDeath;
        }
    }

    private void Start()
    {
        GameObject baseObj = GameObject.FindGameObjectWithTag("Base");
        if (baseObj != null)
        {
            target = baseObj.transform;
        }
    }

    private void FixedUpdate()
    {
        UpdateSlowTimer();
        if (target == null) return;

        Vector2 direction = (target.position - transform.position).normalized;
        Vector2 move = direction * movespeed * slowMultiplier;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            move += knockbackVelocity;
        }

        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
    }

    public void ApplyKnockback(Vector2 hitDirection, float force)
    {
        knockbackVelocity = hitDirection.normalized * force * 4f;
        knockbackTimer = 0.12f;
    }
    public void TakeDamage(int damage)
    {
        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }


    private void HandleDeath()
    {
        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Base"))
        {
            Health baseHealth = collision.gameObject.GetComponent<Health>();
            if (baseHealth != null)
            {
                baseHealth.TakeDamage(damageToBase);
            }

            Destroy(gameObject);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                Health playerHealth = collision.gameObject.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageToPlayer);
                }
                PlayerController playerMovement = collision.gameObject.GetComponent<PlayerController>();
                if (playerMovement != null)
                {
                    playerMovement.ApplyKnockback(transform.position, knockbackForce);
                }

                lastAttackTime = Time.time;
            }
        }
    }

    private void UpdateSlowTimer()
    {
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                slowMultiplier = 1f;
            }
        }
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        float targetMultiplier = Mathf.Clamp(1f - slowPercent, 0.1f, 1f);
        if (targetMultiplier < slowMultiplier || slowTimer <= 0f)
        {
            slowMultiplier = targetMultiplier;
        }
        slowTimer = Mathf.Max(slowTimer, duration);
    }
}