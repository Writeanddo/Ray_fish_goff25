using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public GameObject optionsPanel;
    public GameObject creditsPanel;
    public GameObject menuText;

    // --- UI panels ---
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
        creditsPanel.SetActive(false);
        menuText.SetActive(false);

    }

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
        optionsPanel.SetActive(false);
        menuText.SetActive(false);
    }

    public void CloseAll()
    {
        optionsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        menuText.SetActive(true);
    }

    // --- Game actions ---
    public void OnNewGame()
    {
        // Calls LevelManager logic
        LevelManager.Instance.ResetProgressAndStart();
    }

    public void OnContinue()
    {
        LevelManager.Instance.ContinueFromSave();
    }

    public void OnExit()
    {
        Application.Quit();
    }
}
