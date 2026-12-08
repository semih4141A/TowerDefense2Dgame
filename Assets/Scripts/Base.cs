using System.Collections;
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
        if (health != null)
        {

            health.OnDeath += HandleBaseDestroyed;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {

            health.OnDeath -= HandleBaseDestroyed;
        }
    }



    private void HandleBaseDestroyed()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame();
        }

    }
}