using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class Waypoints : MonoBehaviour
{
    [HideInInspector]
    public Transform[] points;

    [Header("Debug / Visual Settings")]
    public Key toggleKey = Key.P;
    public bool showAtStart = false;
    public Color gizmoColor = Color.yellow;
    public Color pathColor = new Color(0.85f, 0.75f, 0.55f, 1f);
    public float pathWidth = 0.6f;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        points = new Transform[transform.childCount];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = transform.GetChild(i);
        }

        SetupLineRenderer();
        lineRenderer.enabled = showAtStart;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
        {
            lineRenderer.enabled = !lineRenderer.enabled;
        }
    }

    private void SetupLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null || points.Length == 0) return;

        lineRenderer.positionCount = points.Length;
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 pos = points[i].position;
            pos.z = 0f;
            lineRenderer.SetPosition(i, pos);
        }

        lineRenderer.startWidth = pathWidth;
        lineRenderer.endWidth = pathWidth;
        lineRenderer.useWorldSpace = true;
        lineRenderer.numCornerVertices = 4;
        lineRenderer.numCapVertices = 4;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = pathColor;
        lineRenderer.endColor = pathColor;
        lineRenderer.sortingOrder = -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform current = transform.GetChild(i);
            Gizmos.DrawSphere(current.position, 0.2f);

            if (i < transform.childCount - 1)
            {
                Transform next = transform.GetChild(i + 1);
                Gizmos.DrawLine(current.position, next.position);
            }
        }
    }
}