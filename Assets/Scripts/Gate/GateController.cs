using UnityEngine;
using TMPro;

public class GateController : MonoBehaviour
{
    [Header("Setup")]
    public TextMeshPro textMesh;       // Reference to TextMeshPro
    public int requiredFish = 7;       // Number of fish needed to open gate
    public Material closedMaterial;    // Default material
    public Material openMaterial;      // Material when gate opens (green)

    [HideInInspector]
    public bool isGateClosed = false;  // Gate state

    private int currentDisplayNumber;  // Number shown on gate
    private bool gateOpened = false;   // Internal flag for once-opened

    private void Start()
    {
        ResetGate();
    }

    private void ResetGate()
    {
        currentDisplayNumber = requiredFish;
        UpdateText();
        UpdateMaterial(closedMaterial);
        isGateClosed = false;
        gateOpened = false;
    }

    private void UpdateText()
    {
        if (textMesh != null)
            textMesh.text = currentDisplayNumber.ToString();
    }

    private void UpdateMaterial(Material mat)
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null && mat != null)
            rend.material = mat;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gateOpened) return;

        FlockManager flock = other.GetComponent<FlockManager>();
        if (flock == null) return;


        int totalFish = flock.currentChildFishCount + 1;

        int remaining = requiredFish - totalFish;

        if (remaining <= 0)
        {

            currentDisplayNumber = 0;
            isGateClosed = true;
            gateOpened = true;
            UpdateMaterial(openMaterial);
        }
        else
        {

            currentDisplayNumber = remaining;
        }

        UpdateText();
    }

    private void OnTriggerExit(Collider other)
    {
        if (gateOpened) return; 

        FlockManager flock = other.GetComponent<FlockManager>();
        if (flock == null) return;


        currentDisplayNumber = requiredFish;
        UpdateText();
    }
}
