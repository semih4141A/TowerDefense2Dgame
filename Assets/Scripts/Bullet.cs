using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    public int damage = 1;
    public int maxHits = 1;
    public float knockbackForce = 0f;

    private int currentHits = 0;
    private Enemy lastHitEnemy;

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
            if (enemy != null && enemy != lastHitEnemy)
            {
                lastHitEnemy = enemy;
                currentHits++;
                enemy.TakeDamage(damage);

                if (knockbackForce > 0f)
                {
                    Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
                    if (enemyRb != null)
                    {
                        enemyRb.AddForce(transform.right * knockbackForce, ForceMode2D.Impulse);
                    }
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
