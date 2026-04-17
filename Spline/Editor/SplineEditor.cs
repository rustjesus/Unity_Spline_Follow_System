using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Spline))]
public class SplineEditor : Editor
{
    private Spline spline;

    private void OnEnable()
    {
        spline = (Spline)target;
    }

    private void OnSceneGUI()
    {
        if (spline.points == null) return;

        // Draw and move points
        for (int i = 0; i < spline.points.Count; i++)
        {
            EditorGUI.BeginChangeCheck();

            Vector3 worldPos = spline.transform.TransformPoint(spline.points[i]);
            Vector3 newWorld = Handles.PositionHandle(worldPos, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(spline, "Move Point");
                spline.points[i] = spline.transform.InverseTransformPoint(newWorld);
            }
        }

        HandleInput();
    }

    private void HandleInput()
    {
        Event e = Event.current;

        if (e.shift && e.type == EventType.MouseDown && e.button == 0)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Undo.RecordObject(spline, "Add Point");
                spline.points.Add(spline.transform.InverseTransformPoint(hit.point));
                e.Use();
            }
        }
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Add Point"))
        {
            Undo.RecordObject(spline, "Add Point");

            Vector3 newPoint = spline.points.Count > 0
                ? spline.points[spline.points.Count - 1] + Vector3.forward
                : Vector3.zero;

            spline.points.Add(newPoint);
        }

        if (GUILayout.Button("Clear Points"))
        {
            Undo.RecordObject(spline, "Clear Points");
            spline.points.Clear();
        }
    }
}