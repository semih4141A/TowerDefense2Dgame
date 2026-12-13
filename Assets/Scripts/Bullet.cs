using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    public int damage = 1;
    public int maxHits = 1;
    public float knockbackForce = 0f;

    private int currentHits = 0;
    private List<Enemy> hitEnemies = new List<Enemy>();

    public void Setup(int _damage, float _speed, int _maxHits)
    {
        damage = _damage;
        speed = _speed;
        maxHits = _maxHits;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null && !hitEnemies.Contains(enemy))
            {
                hitEnemies.Add(enemy);
                currentHits++;
                enemy.TakeDamage(damage);

                if (knockbackForce > 0f)
                {
                    enemy.ApplyKnockback(transform.right, knockbackForce);
                }

                if (currentHits >= maxHits)
                {
                    Destroy(gameObject);
                }
            }
        }
        else if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}