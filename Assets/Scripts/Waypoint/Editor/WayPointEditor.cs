using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Waypoint))]
public class WayPointEditor : Editor
{
    private Waypoint WaypointTarget => target as Waypoint;

    private void OnSceneGUI()
    {
        if(WaypointTarget.Points == null || WaypointTarget.Points.Length == 0)
        {
            return;
        }
        Handles.color = Color.green;
        for(int i=0;i < WaypointTarget.Points.Length; i++)
        {
            EditorGUI.BeginChangeCheck();

            Vector3 currentPos = WaypointTarget.EntityPosition + WaypointTarget.Points[i];
            Vector3 newPos = Handles.FreeMoveHandle(currentPos, 0.5f, Vector3.one * 0.5f, Handles.SphereHandleCap);

            //Subscript showing the number of waypoint
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.black;
            style.fontSize = 12;
            Handles.Label(currentPos+new Vector3(0.2f,-0.2f,0), (i+1).ToString(), style);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(WaypointTarget, "Move Waypoint");
                WaypointTarget.Points[i] = newPos - WaypointTarget.EntityPosition;

            }
        }
    }
    
}
