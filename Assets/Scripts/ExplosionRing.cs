using UnityEngine;

public class ExplosionRing : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float duration = 0.35f;

    private SpriteRenderer sr;
    private float targetScale;
    private float elapsed;
    private Color startColor;

    public void Setup(float radius)
    {
        sr = GetComponent<SpriteRenderer>();
        startColor = sr.color;
        targetScale = radius * 2f;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = elapsed / duration;

        transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * targetScale, t);

        Color c = startColor;
        c.a = Mathf.Lerp(startColor.a, 0f, t);
        sr.color = c;

        if (elapsed >= duration)
            Destroy(gameObject);
    }
}