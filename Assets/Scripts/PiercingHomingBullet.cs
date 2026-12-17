using System.Collections.Generic;
using UnityEngine;

public class PiercingHomingBullet : MonoBehaviour
{
    [Header("Temel Ayarlar")]
    public float speed = 15f;
    public int damage = 1;
    public float lifeTime = 4f;

    [Header("Delip Geçme (Piercing)")]
    public int pierceCount = 3;
    public float searchRadius = 5f;

    private Transform target;
    private Vector2 moveDirection = Vector2.right;
    private HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    public void Setup(Transform _target, int _damage, float _speed, int _pierceCount)
    {
        target = _target;
        damage = _damage;
        speed = _speed;
        pierceCount = _pierceCount;

        if (target != null)
        {
            moveDirection = (target.position - transform.position).normalized;
            RotateTowards(moveDirection);
        }
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (target != null)
        {
            moveDirection = (target.position - transform.position).normalized;
        }

        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
        RotateTowards(moveDirection);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;

        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy == null || hitEnemies.Contains(enemy)) return;

        hitEnemies.Add(enemy);
        enemy.TakeDamage(damage);
        pierceCount--;

        if (pierceCount <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            target = FindNextTarget();
        }
    }

    private Transform FindNextTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRadius);
        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy == null || hitEnemies.Contains(enemy)) continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = hit.transform;
            }
        }

        return closest;
    }

    private void RotateTowards(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}