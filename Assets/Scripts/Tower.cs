using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("General Settings")]
    public string towerName = "Archer";
    public int buildCost = 5;
    public Transform firePoint;

    [Header("Combat Stats")]
    public float range = 5f;
    public float fireRate = 1f;
    public int damage = 2;
    public float bulletSpeed = 15f;

    [Header("Projectile Settings")]
    public bool isHoming = true;
    public GameObject bulletPrefab;

    [Header("Ballista (Piercing)")]
    public int maxPierceHits = 1;

    [Header("Cannoneer (Area Splash)")]
    public float explosionRadius = 0f;

    [Header("Ice Wizard (Slow)")]
    public float slowPercent = 0f;
    public float slowDuration = 2.5f;

    private float fireCountdown = 0f;
    private Transform target;

    private void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        fireCountdown -= Time.deltaTime;
        FindNearestTarget();

        if (target == null) return;

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
    }

    private void FindNearestTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }

    private void Shoot()
    {
        Vector2 direction = (target.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(0f, 0f, angle);

        GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, bulletRotation);

        PiercingHomingBullet piercingHoming = bulletGO.GetComponent<PiercingHomingBullet>();
        if (piercingHoming != null)
        {
            piercingHoming.Setup(target, damage, bulletSpeed, maxPierceHits);
            SFXManager.Instance.PlayBallista();
            return;
        }

        if (isHoming)
        {
            bulletGO.GetComponent<HomingBullet>().Setup(target, damage, bulletSpeed, explosionRadius, slowPercent, slowDuration);

            if (explosionRadius > 0f)
                SFXManager.Instance.PlayCannon();
            else if (slowPercent > 0f)
                SFXManager.Instance.PlayIceSpell();
            else
                SFXManager.Instance.PlayArrow();
        }
        else
        {
            bulletGO.GetComponent<Bullet>().Setup(damage, bulletSpeed, maxPierceHits);
            SFXManager.Instance.PlayArrow();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}