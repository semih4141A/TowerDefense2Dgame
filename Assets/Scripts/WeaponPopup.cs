using System.Collections;
using UnityEngine;
using TMPro;

public class WeaponPopup : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private TMP_Text weaponText;
    [SerializeField] private Vector3 offset = new Vector3(0f, -0.9f, 0f);
    [SerializeField] private float stayDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.5f;

    private Transform playerTransform;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        playerTransform = player.transform;
        weaponText.alpha = 0f;
    }

    private void OnEnable()
    {
        player.OnWeaponChanged += ShowWeaponText;
    }

    private void OnDisable()
    {
        player.OnWeaponChanged -= ShowWeaponText;
    }

    private void LateUpdate()
    {
        if (playerTransform == null)
        {
            gameObject.SetActive(false);
            return;
        }
        transform.position = playerTransform.position + offset;
        transform.rotation = Quaternion.identity;
    }

    private void ShowWeaponText(bool isShotgun)
    {
        weaponText.text = isShotgun ? "SHOTGUN MODE" : "RIFLE MODE";

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        weaponText.alpha = 1f;
        yield return new WaitForSeconds(stayDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            weaponText.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        weaponText.alpha = 0f;
    }
}