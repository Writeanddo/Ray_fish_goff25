using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Settings")]
    public LevelDatabase levelDatabase;

    private const string SaveKey = "CurrentLevelIndex";
    private int currentLevelIndex = 0;

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadProgress();
    }

    // Load player progress from PlayerPrefs
    private void LoadProgress()
    {
        currentLevelIndex = PlayerPrefs.GetInt(SaveKey, 0);
    }

    // Save player progress to PlayerPrefs
    private void SaveProgress()
    {
        PlayerPrefs.SetInt(SaveKey, currentLevelIndex);
        PlayerPrefs.Save();
    }

    // Load a level by index and update save
    public void LoadLevel(int index)
    {
        LevelData lvl = levelDatabase.GetLevelByIndex(index);
        if (lvl == null)
        {
            Debug.LogError("Invalid level index.");
            return;
        }

        currentLevelIndex = index;
        SaveProgress();
        SceneManager.LoadScene(lvl.sceneName);
    }
    public void LoadMainMenu()
    {

        SaveProgress();
        SceneManager.LoadScene("mainmenu");
    }
    // Load next level
    public void LoadNextLevel()
    {
        int nextIndex = currentLevelIndex + 1;

        if (nextIndex >= levelDatabase.levels.Length)
        {
            Debug.Log("No more levels.");
            return;
        }

        LoadLevel(nextIndex);
    }

    // Continue game from save
    public void ContinueFromSave()
    {
        LoadLevel(currentLevelIndex);
    }

    // Reset progress and go to first level
    public void ResetProgressAndStart()
    {
        currentLevelIndex = 0;
        SaveProgress();

        LevelData first = levelDatabase.GetFirstLevel();
        if (first != null)
            SceneManager.LoadScene(first.sceneName);
    }

    // Get current level for UI if needed
    public LevelData GetCurrentLevel()
    {
        return levelDatabase.GetLevelByIndex(currentLevelIndex);
    }
}
