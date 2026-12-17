using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 15f;
    public int damage = 1;
    public float lifetime = 5f;

    [Header("Special Effects (Optional)")]
    public float explosionRadius = 0f;
    [Range(0f, 1f)] public float splashDamageMultiplier = 0.5f;
    [Range(0f, 0.9f)] public float slowPercent = 0f;
    public float slowDuration = 2f;

    [Header("Visual Effects")]
    public GameObject explosionEffectPrefab;

    [SerializeField] private ExplosionRing ringPrefab;

    private Transform target;
    private Vector3 lastDirection = Vector3.right;

    public void Setup(Transform _target, int _damage, float _speed, float _explosionRadius = 0f, float _slowPercent = 0f, float _slowDuration = 2f)
    {
        target = _target;
        damage = _damage;
        speed = _speed;
        explosionRadius = _explosionRadius;
        slowPercent = _slowPercent;
        slowDuration = _slowDuration;

        lastDirection = (target.position - transform.position).normalized;
        RotateTowards(lastDirection);
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (target != null)
        {
            lastDirection = (target.position - transform.position).normalized;
            RotateTowards(lastDirection);

            if (Vector2.Distance(transform.position, target.position) <= 0.25f)
            {
                HitTarget(target.GetComponent<Enemy>());
                return;
            }
        }

        transform.position += lastDirection * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (target == null && other.CompareTag("Enemy"))
        {
            HitTarget(other.GetComponent<Enemy>());
        }
    }

    private void HitTarget(Enemy primaryEnemy)
    {
        if (primaryEnemy != null)
        {
            primaryEnemy.TakeDamage(damage);

            if (slowPercent > 0f)
            {
                primaryEnemy.ApplySlow(slowPercent, slowDuration);
                if (explosionRadius <= 0f)
                {
                    Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
                }
            }
        }

        if (explosionRadius > 0f)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

            int splashDamage = Mathf.Max(1, Mathf.RoundToInt(damage * splashDamageMultiplier));
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            ExplosionRing ring = Instantiate(ringPrefab, transform.position, Quaternion.identity);
            ring.Setup(explosionRadius);
            SFXManager.Instance.PlayCannon();

            foreach (Collider2D hit in hits)
            {
                if (!hit.CompareTag("Enemy")) continue;

                Enemy splashEnemy = hit.GetComponent<Enemy>();
                if (splashEnemy != primaryEnemy)
                {
                    splashEnemy.TakeDamage(splashDamage);
                    if (slowPercent > 0f)
                    {
                        splashEnemy.ApplySlow(slowPercent, slowDuration);
                    }
                }
            }
        }

        Destroy(gameObject);
    }

    private void RotateTowards(Vector3 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}