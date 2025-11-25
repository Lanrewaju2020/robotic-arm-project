using UnityEngine;

public class MeasureDistance : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(pointA.position, pointB.position);

            float dist = Vector3.Distance(pointA.position, pointB.position);
            UnityEditor.Handles.Label(
                (pointA.position + pointB.position) / 2,
                $"{dist:F3} m"
            );
        }
    }
}
