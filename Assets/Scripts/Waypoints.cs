using UnityEngine;

public class Waypoints : MonoBehaviour
{
    [HideInInspector]
    public Transform[] points;

    [Header("Debug / Visual Settings")]
    public Color gizmoColor = Color.yellow;

    private void Awake()
    {
        points = new Transform[transform.childCount];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = transform.GetChild(i);
        }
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