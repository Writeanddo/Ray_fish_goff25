using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelDesignViews))]
public class LevelDesignViewsEditor : Editor
{
    public override void OnInspectorGUI()
    {

        DrawDefaultInspector();

        LevelDesignViews script = (LevelDesignViews)target;

        GUILayout.Space(10);
        GUILayout.Label("Level Design Camera View Controls", EditorStyles.boldLabel);

        // ---


        DrawSectionControl("Section 1", ref script.cameraTransformSection1, script);


        DrawSectionControl("Section 2", ref script.cameraTransformSection2, script);


        DrawSectionControl("Section 3", ref script.cameraTransformSection3, script);

        DrawSectionControl("Section 4", ref script.cameraTransformSection4, script);
    }


    private void DrawSectionControl(string label, ref Transform targetTransform, LevelDesignViews script)
    {
        GUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label(label, EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();

 
        if (GUILayout.Button($"SET {label} (Capture Scene View)"))
        {
            SetTransformFromSceneView(ref targetTransform, script, label);
        }

  
        if (GUILayout.Button($"GO TO {label} (Align Scene View)"))
        {
            AlignSceneViewToTransform(targetTransform);
        }

        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
        GUILayout.Space(5);
    }

    // ---

 
    private void SetTransformFromSceneView(ref Transform targetTransform, LevelDesignViews script, string nameSuffix)
    {
        if (SceneView.lastActiveSceneView == null)
        {
            Debug.LogWarning("No active Scene View found!");
            return;
        }


        if (targetTransform == null)
        {
            GameObject newObj = new GameObject($"CamView_{nameSuffix}");
            newObj.transform.SetParent(script.transform);
            targetTransform = newObj.transform;
            Undo.RegisterCreatedObjectUndo(newObj, $"Create {nameSuffix} View");
            Debug.Log($"Created new Transform for {nameSuffix}");
        }

 
        Undo.RecordObject(targetTransform, $"Set {nameSuffix}");

        Camera sceneCam = SceneView.lastActiveSceneView.camera;
        targetTransform.position = sceneCam.transform.position;
        targetTransform.rotation = sceneCam.transform.rotation;

        EditorUtility.SetDirty(script);
        Debug.Log($"{nameSuffix} Updated!");
    }


    private void AlignSceneViewToTransform(Transform targetTransform)
    {
        if (targetTransform == null)
        {
            Debug.LogError("Transform is not assigned! Please set it first.");
            return;
        }

        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.AlignViewToObject(targetTransform);
        }
    }
}