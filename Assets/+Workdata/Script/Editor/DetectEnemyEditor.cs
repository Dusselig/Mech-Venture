using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(DetectEnemy))]
public class DetectEnemyEditor : Editor
{
    private void OnSceneGUI()
    {
        DetectEnemy fov = (DetectEnemy)target;
        Handles.color = Color.white;
        Handles.DrawWireArc(fov.transform.position, Vector3.up, Vector3.forward, 360, fov.radius);

        Vector3 viewAngle01 = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.angle / 2);
        Vector3 viewAngle02 = DirectionFromAngle(fov.transform.eulerAngles.y, fov.angle / 2);

        Handles.color = Color.yellow;
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle01 * fov.radius);
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle02 * fov.radius);
        
    }

    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        angleInDegrees += eulerY;

        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
    
    /*
    private void OnSceneGUI()
    {
        DetectEnemy player = (DetectEnemy)target;
        
        Color c = Color.yellow;
        
        Handles.color = new Color(c.r, c.g, c.b, 1);
        Handles.DrawSolidDisc(player.transform.position, player.transform.up,player.radius);

        Handles.color = c;
        player.radius = Handles.ScaleValueHandle(player.radius, player.transform.position + player.transform.forward * player.radius,player.transform.rotation, 3, Handles.SphereHandleCap, 1);
    }
    */
}
