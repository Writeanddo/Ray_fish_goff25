using UnityEngine;

public class ActivatePanelOnTrigger : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject uiPanel;          // UI panel to activate
    [SerializeField] private GameObject flockManager;     // The specific object that should trigger the panel


    private void Awake()
    {
        if (uiPanel == null)
            Debug.LogError("uiPanel is not assigned.");

        if (flockManager == null)
            Debug.LogError("flockManager is not assigned.");
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger if THIS exact object touched the collider
        if (other.gameObject == flockManager)
        {
            if (uiPanel != null)
                uiPanel.SetActive(true);
        }
    }

}
