using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GateController : MonoBehaviour
{
    [Header("Torch Setup")]
    public List<Torch> torches;   // Torches assigned in inspector

    [Header("Gate Setup")]
    private int requiredFish = 7;
    public GateType gateType = GateType.Exit;
    [HideInInspector] public bool isGateClosed = false;

    public float openingDuration = 1f;
    public GameObject gateCollider;

    private bool gateOpened = false;
    private bool isOpening = false;
    private Vector3 initialLocalPos;
    private Coroutine currentGateRoutine;

    [HideInInspector] public int activeHandles = 0;

    public enum GateType
    {
        Exit,
        Locked,
    }

    private void Start()
    {
        requiredFish = torches.Count;
        initialLocalPos = transform.localPosition;
        ResetGate();
    }

    private void ResetGate()
    {
        gateOpened = false;
        isGateClosed = false;
        ResetTorches();
    }

    void ResetTorches()
    {
        if (torches == null) return;
        for (int i = 0; i < torches.Count; i++)
            torches[i].TurnOff();
    }

    void LightTorches(int count)
    {
        if (torches == null) return;

        for (int i = 0; i < torches.Count; i++)
        {
            bool shouldBeOn = i < count;
            if (shouldBeOn) torches[i].TurnOn();
            else torches[i].TurnOff();
        }
    }

    private void OpenTheGate()
    {
      //  if (gateType != GateType.Locked) return;

        // Stop any ongoing movement
        if (currentGateRoutine != null)
            StopCoroutine(currentGateRoutine);

        currentGateRoutine = StartCoroutine(SmoothOpen());
    }

    private IEnumerator SmoothOpen()
    {
        isOpening = true;

        float t = 0f;
        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.Euler(startRot.eulerAngles.x, startRot.eulerAngles.y + 90f, startRot.eulerAngles.z);
        Vector3 startPos = transform.localPosition;
        Vector3 targetPos = new Vector3(startPos.x, -5f, startPos.z); // relative to current pos
        Debug.Log("Open");
        while (t < 1f)
        {
            t += Time.deltaTime / openingDuration;
            if (gateType == GateType.Exit) 
            { 
                transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
            } 
            else if (gateType == GateType.Locked) { 
                transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            }
            yield return null;
        }
        if (gateType == GateType.Locked)
        {
            transform.localPosition = targetPos;
        }
        isOpening = false;
        currentGateRoutine = null;

        if (gateCollider != null)
            gateCollider.SetActive(false);
    }

    private IEnumerator SmoothClose()
    {
        isOpening = true;

        float t = 0f;
        Vector3 startPos = transform.localPosition;
        Vector3 targetPos = initialLocalPos; // absolute initial position

        while (t < 1f)
        {
            t += Time.deltaTime / openingDuration;
            transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.localPosition = targetPos;
        isOpening = false;
        currentGateRoutine = null;

        if (gateCollider != null)
            gateCollider.SetActive(true);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (gateOpened) return;

        FlockManager flockManager = other.GetComponent<FlockManager>();
        FlockAgent flockAgent = other.GetComponent<FlockAgent>();

        // Exit Gate Logic
        if (gateType == GateType.Exit && flockManager != null)
        {
            int totalFish = flockManager.currentChildFishCount + 1;
            int litCount = Mathf.Clamp(totalFish, 0, requiredFish);

            LightTorches(litCount);

            if (totalFish >= requiredFish)
            {
                isGateClosed = true;
                gateOpened = true;
                OpenTheGate();
            }
        }
    }
    public void CloseLockedGate()
    {
        if (gateType != GateType.Locked) return;
        if (!gateOpened) return;

        gateOpened = false;
        isGateClosed = false;

        // Stop any ongoing movement
        if (currentGateRoutine != null)
            StopCoroutine(currentGateRoutine);

        currentGateRoutine = StartCoroutine(SmoothClose());
    }


    public void OpenLockedGate()
    {
        if (gateType != GateType.Locked) return;
        if (gateOpened) return;

        gateOpened = true;
        isGateClosed = true;

        OpenTheGate();
    }


    private void OnTriggerExit(Collider other)
    {
        if (gateOpened) return;

        FlockManager flock = other.GetComponent<FlockManager>();
        if (flock == null) return;

        ResetTorches();
    }
}
