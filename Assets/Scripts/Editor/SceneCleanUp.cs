using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class SceneCleanUp : EditorWindow
{
    public KeywordGroupingConfig config;  // ScriptableObject reference
    private Vector2 scroll;

    [MenuItem("Tools/Scene Clean Up")]
    public static void ShowWindow()
    {
        GetWindow<SceneCleanUp>("SceneCleanUp");
    }

    void OnGUI()
    {
        GUILayout.Label("Keyword Grouping Tool", EditorStyles.boldLabel);

        // Assign config file
        config = (KeywordGroupingConfig)EditorGUILayout.ObjectField("Config", config, typeof(KeywordGroupingConfig), false);

        if (config == null)
        {
            EditorGUILayout.HelpBox("Assign a KeywordGroupingConfig file.", MessageType.Info);
            return;
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Run Grouping", GUILayout.Height(30)))
            RunGrouping();
    }

    private void RunGrouping()
    {
       
        var roots = UnityEngine.SceneManagement.SceneManager
            .GetActiveScene()
            .GetRootGameObjects();

        foreach (var entry in config.entries)
        {
            if (string.IsNullOrEmpty(entry.keyword) || string.IsNullOrEmpty(entry.parentName))
                continue;

         
            GameObject parentObj = GameObject.Find(entry.parentName);

        
            if (parentObj == null)
            {
                parentObj = new GameObject(entry.parentName);
            }


            foreach (var root in roots)
            {
            
                if (root.transform.parent != null)
                    continue;

                if (root.name.ToLower().Contains(entry.keyword.ToLower()))
                {
                    root.transform.SetParent(parentObj.transform);
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );

        Debug.Log("Grouping completed safely.");
    }
}
