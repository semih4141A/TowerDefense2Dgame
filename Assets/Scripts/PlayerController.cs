using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private Rigidbody2D rb;

    [Header("Player Visuals")]
    public SpriteRenderer playerVisual;
    public Sprite rifleSprite;
    public Sprite idleSprite;
    public Sprite shotgunSprite;
    public float shootVisualDuration = 0.25f;
    private float shootVisualTimer = 0f;

    [Header("Visual Effects")]
    public GameObject muzzleFlashPrefab;
    public float rifleMuzzleScale = 1f;
    public float shotgunMuzzleScale = 2f;

    [Header("Crosshair Shooting")]
    public Transform crosshair;
    public float crosshairDistance = 2f;
    public Transform firePoint;
    public GameObject bulletPrefab;

    [Header("Shotgun Mode")]
    public bool isShotgunMode = false;
    public float rifleFireRate = 0.2f;
    public float shotgunFireRate = 0.7f;
    public int shotgunPelletCount = 5;
    public float shotgunSpreadAngle = 25f;
    public float shotgunBulletLifetime = 0.35f;
    public float shotgunKnockback = 1.5f;
    private float nextFireTime = 0f;
    private Vector2 knockbackVelocity;
    private float knockbackTimer = 0f;

    [Header("Economy")]
    public int coins = 0;

    public event Action<int> OnCoinsChanged;
    public event Action<bool> OnWeaponChanged;

    private Vector2 mouseworldposition;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdatePlayerVisual();
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameEnded || Time.timeScale == 0f) return;

        mouseworldposition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        UpdateCrosshairPosition();

        if (shootVisualTimer > 0f)
        {
            shootVisualTimer -= Time.deltaTime;
        }
        UpdatePlayerVisual();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsGameEnded) return;

        Vector2 move = moveInput.normalized * moveSpeed;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            move += knockbackVelocity;
        }

        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnAttack(InputValue value)
    {
        if (GameManager.Instance.IsGameEnded || Time.time < nextFireTime) return;

        Shoot();
    }

    private void OnSwitchWeapon(InputValue value)
    {
        if (GameManager.Instance.IsGameEnded) return;

        isShotgunMode = !isShotgunMode;
        OnWeaponChanged?.Invoke(isShotgunMode);
        UpdatePlayerVisual();
    }

    private void UpdateCrosshairPosition()
    {
        Vector2 aimdirection = (mouseworldposition - rb.position).normalized;
        crosshair.position = rb.position + aimdirection * crosshairDistance;

        float angle = Mathf.Atan2(aimdirection.y, aimdirection.x) * Mathf.Rad2Deg;
        crosshair.rotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void UpdatePlayerVisual()
    {
        if (isShotgunMode)
        {
            playerVisual.sprite = shotgunSprite;
        }
        else
        {
            playerVisual.sprite = (shootVisualTimer > 0f) ? rifleSprite : idleSprite;
        }
    }

    private void Shoot()
    {
        if (Time.timeScale == 0f) return;

        shootVisualTimer = shootVisualDuration;

        if (!isShotgunMode)
        {
            nextFireTime = Time.time + rifleFireRate;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            SFXManager.Instance.PlayRifleShot();

            GameObject flash = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            flash.transform.localScale *= rifleMuzzleScale;
        }
        else
        {
            nextFireTime = Time.time + shotgunFireRate;

            GameObject flash = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            flash.transform.localScale *= shotgunMuzzleScale;
            SFXManager.Instance.PlayShotgun();

            float startAngle = -shotgunSpreadAngle / 2f;
            float angleStep = shotgunSpreadAngle / (shotgunPelletCount - 1);

            for (int i = 0; i < shotgunPelletCount; i++)
            {
                float currentOffset = startAngle + (angleStep * i);
                Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, currentOffset);
                GameObject pellet = Instantiate(bulletPrefab, firePoint.position, rot);
                Bullet bulletScript = pellet.GetComponent<Bullet>();
                bulletScript.maxHits = 2;
                bulletScript.knockbackForce = shotgunKnockback;
                Destroy(pellet, shotgunBulletLifetime);
            }
        }
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        OnCoinsChanged?.Invoke(coins);
    }

    public void ApplyKnockback(Vector2 attackerPosition, float force)
    {
        Vector2 knockbackDirection = (transform.position - (Vector3)attackerPosition).normalized;
        knockbackVelocity = knockbackDirection * force * 4f;
        knockbackTimer = 0.15f;
    }
}