using UnityEngine;

public class UIButtonLoadNextLevel : MonoBehaviour
{
    // Called from UI button to load the next level
    public void LoadNext()
    {
        var levelManager = LevelManager.Instance;

        // Make sure the singleton exists
        if (levelManager == null)
        {
            Debug.LogError("SceneManagerSingleton instance not found in the scene.");
            return;
        }

        levelManager.LoadNextLevel();
    }

    // Called from UI button to load the main menu (level index 0)
    public void LoadMainMenu()
    {
        var levelManager = LevelManager.Instance;

        // Validate singleton
        if (levelManager == null)
        {
            Debug.LogError("SceneManagerSingleton instance not found in the scene.");
            return;
        }

        // Call the level loader with index 0
        levelManager.LoadMainMenu();
        Debug.Log("BF");
    }
}
