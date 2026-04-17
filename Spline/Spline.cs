using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class Spline : MonoBehaviour
{
    public List<Vector3> points = new List<Vector3>();

    [Range(2, 50)]
    public int resolution = 10;

    public bool loop = false;
    private void OnDrawGizmos()
    {
        if (points == null || points.Count < 2) return;

        Gizmos.color = Color.green;

        Vector3 prev = GetPoint(0f);
        for (int i = 1; i <= resolution; i++)
        {
            float t = i / (float)resolution;
            Vector3 curr = GetPoint(t);
            Gizmos.DrawLine(prev, curr);
            prev = curr;
        }

        // Draw control points
        Gizmos.color = Color.red;
        foreach (var p in points)
        {
            Gizmos.DrawSphere(transform.TransformPoint(p), 0.1f);
        }
    }

    // Simple Catmull-Rom spline
    public Vector3 GetPoint(float t)
    {
        int count = points.Count;
        if (count < 2) return transform.position;

        if (loop)
        {
            float scaledT = t * count;
            int i = Mathf.FloorToInt(scaledT);

            int i0 = (i - 1 + count) % count;
            int i1 = i % count;
            int i2 = (i + 1) % count;
            int i3 = (i + 2) % count;

            float localT = scaledT - i;

            return transform.TransformPoint(CatmullRom(
                points[i0],
                points[i1],
                points[i2],
                points[i3],
                localT
            ));
        }
        else
        {
            float scaledT = t * (count - 1);
            int i = Mathf.FloorToInt(scaledT);

            int i0 = Mathf.Clamp(i - 1, 0, count - 1);
            int i1 = Mathf.Clamp(i, 0, count - 1);
            int i2 = Mathf.Clamp(i + 1, 0, count - 1);
            int i3 = Mathf.Clamp(i + 2, 0, count - 1);

            float localT = scaledT - i;

            return transform.TransformPoint(CatmullRom(
                points[i0],
                points[i1],
                points[i2],
                points[i3],
                localT
            ));
        }
    }

    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t
        );
    }
}