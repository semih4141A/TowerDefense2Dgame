using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private Health targetHealth;
    [SerializeField] private Image fillImage;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.1f, 0f);

    private Transform targetTransform;

    private void Awake()
    {
        targetTransform = targetHealth.transform;
    }

    private void OnEnable()
    {
        targetHealth.OnHealthChanged += UpdateBar;
    }

    private void OnDisable()
    {
        targetHealth.OnHealthChanged -= UpdateBar;
    }

    private void Start()
    {
        UpdateBar(targetHealth.currentHealth, targetHealth.maxHealth);
    }

    private void LateUpdate()
    {
        transform.position = targetTransform.position + offset;
        transform.rotation = Quaternion.identity;
    }

    private void UpdateBar(int current, int max)
    {
        float ratio = Mathf.Clamp01((float)current / max);
        fillImage.rectTransform.localScale = new Vector3(ratio, 1f, 1f);
        gameObject.SetActive(current > 0);
    }
}