using UnityEngine;

[ExecuteAlways]
public class SplineFollower : MonoBehaviour
{
    [Header("References")]
    public Spline spline;
    public Transform objectToMove;

    [Header("Movement")]
    public float speed = 5f;
    public bool reverse = false;
    public bool playOnStart = true;

    [Header("Pivot Settings")]
    public bool usePivot = true;          //  NEW
    public Vector3 pivotOffset = Vector3.zero; // local offset if NOT using pivot

    [Header("Progress")]
    [Range(0f, 1f)]
    public float t = 0f;

    private bool isPlaying;

    private void Reset()
    {
        spline = GetComponent<Spline>();
    }

    private void Start()
    {
        isPlaying = playOnStart;
    }

    private void Update()
    {
        if (spline == null || objectToMove == null || spline.points.Count < 2)
            return;

        if (Application.isPlaying && isPlaying)
        {
            float dir = reverse ? -1f : 1f;

            t += dir * speed * Time.deltaTime;

            if (spline.loop)
                t = Mathf.Repeat(t, 1f);
            else
                t = Mathf.Clamp01(t);
        }

        MoveObject();
    }
    private void MoveObject()
    {
        Vector3 pos = spline.GetPoint(t);

        float dir = reverse ? -1f : 1f;

        float lookAhead = 0.01f * dir;

        float nextT = t + lookAhead;

        if (spline.loop)
            nextT = Mathf.Repeat(nextT, 1f);
        else
            nextT = Mathf.Clamp01(nextT);

        Vector3 forward = (spline.GetPoint(nextT) - pos).normalized;

        Quaternion rot = objectToMove.rotation;

        if (forward.sqrMagnitude > 0.0001f)
            rot = Quaternion.LookRotation(forward);

        if (usePivot)
        {
            objectToMove.position = pos;
            objectToMove.rotation = rot;
        }
        else
        {
            Vector3 worldOffset = rot * pivotOffset;
            objectToMove.position = pos - worldOffset;
            objectToMove.rotation = rot;
        }
    }

    // Controls
    public void Play() => isPlaying = true;
    public void Pause() => isPlaying = false;
    public void Stop()
    {
        isPlaying = false;
        t = 0f;
    }
}