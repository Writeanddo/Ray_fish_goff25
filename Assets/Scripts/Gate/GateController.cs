using UnityEngine;
using TMPro;
using System.Collections;

public class GateController : MonoBehaviour
{
    [Header("Setup")]
    public TextMeshPro textMesh;       // Reference to TextMeshPro
    public int requiredFish = 7;       // Number of fish needed to open gate
    public GateType gateType = GateType.Exit;
    [HideInInspector]
    public bool isGateClosed = false;  // Gate state

    private int currentDisplayNumber;  // Number shown on gate
    private bool gateOpened = false;   // Internal flag for once-opened
    
    public float openingDuration = 1f;
    public GameObject gateCollider;
    private bool isOpening = false;

    public enum GateType
    {
        Exit,
        Obstacle
    }

    private void Start()
    {
        ResetGate();
    }

    private void ResetGate()
    {
        currentDisplayNumber = requiredFish;
        UpdateText();
        isGateClosed = false;
        gateOpened = false;
    }

    private void UpdateText()
    {
        if (textMesh != null)
            textMesh.text = currentDisplayNumber.ToString();
    }

    private void OpenTheGate()
    {
        if (isOpening) return;
        StartCoroutine(SmoothOpen());
    }

    IEnumerator SmoothOpen()
    {
        isOpening = true;

        float t = 0f;

        // For exit rotations
        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.Euler(
            startRot.eulerAngles.x,
            startRot.eulerAngles.y + 90f,
            startRot.eulerAngles.z);

        // For obstacle translations
        Vector3 startPos = transform.localPosition;
        Vector3 targetPos = startPos + new Vector3(0f, -0.65f, 0f);

        while (t < 1f)
        {
            t += Time.deltaTime / openingDuration;

            if (gateType == GateType.Exit)
            {
                // smooth rotation
                transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
            }
            else if (gateType == GateType.Obstacle)
            {
                // smooth movement
                transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            }

            yield return null;
        }
        isOpening = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (gateOpened) return;

        FlockManager flockManager = other.GetComponent<FlockManager>();
        FlockAgent flockAgent = other.GetComponent<FlockAgent>();
        if(gateType == GateType.Obstacle)
        {
            if (flockAgent != null && (flockAgent.isStrayed || flockAgent.isAgentMother))
            {
                if (requiredFish == 1)
                {
                    currentDisplayNumber = 0;
                    isGateClosed = true;
                    gateOpened = true;
                    OpenTheGate();
                    gateCollider.layer = LayerMask.GetMask("Default");
                }
                UpdateText();
                return;
            }
        }

        if (gateType == GateType.Exit && other.GetComponent<FlockManager>() != null)
        {
            int totalFish = flockManager.currentChildFishCount + 1;

            int remaining = requiredFish - totalFish;

            if (remaining <= 0)
            {

                currentDisplayNumber = 0;
                isGateClosed = true;
                gateOpened = true;
                OpenTheGate();
            }
            else
            {

                currentDisplayNumber = remaining;
            }

            UpdateText();
        }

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
