using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Player Weapons")]
    [SerializeField] private AudioClip rifleShot;
    [SerializeField] private AudioClip shotgun;

    [Header("Towers")]
    [SerializeField] private AudioClip arrow;
    [SerializeField] private AudioClip ballista;
    [SerializeField] private AudioClip cannon;
    [SerializeField] private AudioClip iceSpell;

    [Header("Damage / Hits")]
    [SerializeField] private AudioClip bulletHit;
    [SerializeField] private AudioClip getDamage;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.5f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void Play(AudioClip clip, float volumeMultiplier = 1f, bool randomPitch = true)
    {
        audioSource.pitch = randomPitch ? Random.Range(0.92f, 1.08f) : 1f;
        audioSource.PlayOneShot(clip, sfxVolume * volumeMultiplier);
    }

    public void PlayRifleShot() => Play(rifleShot, 0.4f);
    public void PlayShotgun() => Play(shotgun, 0.85f);
    public void PlayArrow() => Play(arrow, 0.7f);
    public void PlayBallista() => Play(ballista, 1.5f);
    public void PlayCannon() => Play(cannon, 1.5f);
    public void PlayIceSpell() => Play(iceSpell, 0.75f);
    public void PlayBulletHit() => Play(bulletHit, 0.5f);
    public void PlayGetDamage() => Play(getDamage, 0.8f);
}