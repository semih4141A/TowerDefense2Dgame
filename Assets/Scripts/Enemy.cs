using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float movespeed = 2f;
    public int damageToBase = 1;
    public float waypointReachDistance = 0.15f;
    public float minSpacing = 0.65f;

    private float slowTimer = 0f;
    private float slowMultiplier = 1f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    public Color slowColor = new Color(0.4f, 0.75f, 1f, 1f);

    [Header("Player Attack Settings")]
    public int damageToPlayer = 1;
    public float attackCooldown = 1f;
    private float lastAttackTime;
    private float knockbackForce = 1f;

    [Header("Loot & Visuals")]
    public GameObject coinPrefab;
    public GameObject deathEffectPrefab;

    private Waypoints currentPath;
    private int waypointIndex = 0;
    private Rigidbody2D rb;

    private float knockbackSpeed;
    private float knockbackTimer = 0f;
    private float pushBoostSpeed = 0f;
    private float convoySpeedCap = float.MaxValue;
    private Health health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        originalColor = spriteRenderer.color;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    public void SetPath(Waypoints path)
    {
        currentPath = path;
        waypointIndex = 0;
        transform.position = currentPath.points[0].position;
    }

    private void FixedUpdate()
    {
        UpdateSlowTimer();

        if (currentPath == null || waypointIndex >= currentPath.points.Length) return;

        Vector2 currentPos = rb.position;
        Vector2 targetPos = currentPath.points[waypointIndex].position;

        float baseSpeed = (movespeed * slowMultiplier) + pushBoostSpeed;
        float totalSpeed = Mathf.Min(baseSpeed, convoySpeedCap);

        pushBoostSpeed = 0f;
        convoySpeedCap = float.MaxValue;

        Vector2 newPos = Vector2.MoveTowards(currentPos, targetPos, totalSpeed * Time.fixedDeltaTime);

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            Vector2 backDir = (currentPos - targetPos).normalized;
            newPos += backDir * knockbackSpeed * Time.fixedDeltaTime;
        }

        rb.MovePosition(newPos);

        if (Vector2.Distance(newPos, targetPos) <= waypointReachDistance)
        {
            waypointIndex++;
        }
    }

    public void ApplyKnockback(Vector2 hitDirection, float force)
    {
        knockbackSpeed = force * 4f;
        knockbackTimer = 0.12f;
    }

    public void TakeDamage(int damage)
    {
        health.TakeDamage(damage);
        SFXManager.Instance.PlayBulletHit();
    }

    private void HandleDeath()
    {
        Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        Instantiate(coinPrefab, transform.position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Base"))
        {
            other.GetComponent<Health>().TakeDamage(damageToBase);
            SFXManager.Instance.PlayGetDamage();
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                other.GetComponent<Health>().TakeDamage(damageToPlayer);
                other.GetComponent<PlayerController>().ApplyKnockback(transform.position, knockbackForce);
                SFXManager.Instance.PlayGetDamage();
                lastAttackTime = Time.time;
            }
        }

        if (other.CompareTag("Enemy"))
        {
            if (currentPath == null || waypointIndex >= currentPath.points.Length) return;

            Enemy otherEnemy = other.GetComponent<Enemy>();
            Vector2 moveDir = ((Vector2)currentPath.points[waypointIndex].position - rb.position).normalized;
            Vector2 toOther = otherEnemy.rb.position - rb.position;

            bool otherIsAhead = Vector2.Dot(moveDir, toOther.normalized) > 0.3f;

            if (otherIsAhead)
            {
                float dist = toOther.magnitude;

                if (dist < minSpacing)
                {
                    convoySpeedCap = 0f;
                }
                else
                {
                    float frontSpeed = otherEnemy.movespeed * otherEnemy.slowMultiplier;
                    float pushedFrontSpeed = this.movespeed > otherEnemy.movespeed
                        ? frontSpeed + (this.movespeed - otherEnemy.movespeed) * 0.5f
                        : frontSpeed;

                    convoySpeedCap = Mathf.Min(convoySpeedCap, pushedFrontSpeed);
                }
            }
            else if (otherEnemy.movespeed > this.movespeed)
            {
                pushBoostSpeed = Mathf.Max(pushBoostSpeed, (otherEnemy.movespeed - this.movespeed) * 0.5f);
            }
        }
    }

    private void UpdateSlowTimer()
    {
        if (slowTimer > 0f)
        {
            slowTimer -= Time.fixedDeltaTime;
            if (slowTimer <= 0f)
            {
                slowMultiplier = 1f;
                spriteRenderer.color = originalColor;
            }
            else
            {
                spriteRenderer.color = slowColor;
            }
        }
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        float targetMultiplier = Mathf.Clamp(1f - slowPercent, 0.1f, 1f);
        if (targetMultiplier < slowMultiplier || slowTimer <= 0f) slowMultiplier = targetMultiplier;
        slowTimer = Mathf.Max(slowTimer, duration);
        spriteRenderer.color = slowColor;
    }
}