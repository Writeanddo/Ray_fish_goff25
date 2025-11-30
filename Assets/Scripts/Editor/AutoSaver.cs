using Codice.Client.BaseCommands.BranchExplorer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class AutoSaver
{

    private static float interval = 300f;

    private static double lastSaveTime;

    static AutoSaver()
    {

        EditorApplication.update += OnEditorUpdate;
        lastSaveTime = EditorApplication.timeSinceStartup;
    }

    private static void OnEditorUpdate()
    {
     
        if (EditorApplication.timeSinceStartup - lastSaveTime >= interval)
        {
            SaveAllScenes();
            lastSaveTime = EditorApplication.timeSinceStartup;
        }
    }

    private static void SaveAllScenes()
    {

        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();

        Debug.Log("Save Shod!");
    }
}
