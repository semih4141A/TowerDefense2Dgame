using UnityEngine;

public class Base : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleBaseDestroyed;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleBaseDestroyed;
    }

    private void HandleBaseDestroyed()
    {
        GameManager.Instance.EndGame();
    }
}