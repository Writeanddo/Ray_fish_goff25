using UnityEngine;

public class LevelDesignViews : MonoBehaviour
{
    [Header("Camera Positions")]
    public Transform cameraTransformSection1;
    public Transform cameraTransformSection2;
    public Transform cameraTransformSection3;
    public Transform cameraTransformSection4;


    private void OnDrawGizmos()
    {
        DrawGizmo(cameraTransformSection1, "1");
        DrawGizmo(cameraTransformSection2, "2");
        DrawGizmo(cameraTransformSection3, "3");
        DrawGizmo(cameraTransformSection4, "4");
    }

    private void DrawGizmo(Transform t, string label)
    {
        if (t != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.matrix = t.localToWorldMatrix;
            Gizmos.DrawFrustum(Vector3.zero, 60, 0.5f, 0.1f, 1f);
   
            Gizmos.DrawCube(Vector3.zero, Vector3.one * 0.2f);
        }
    }
}