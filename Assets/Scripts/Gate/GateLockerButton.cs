using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateLockerButton : MonoBehaviour
{
    public GateController gate;
    public Transform handleTransform;
    public bool isFlipflopped = false;
    public float rotateDuration = 0.5f;
    public Light pointLight;
    public float detectionRadius = 1.5f;

    private bool isHandleOpened = false;
    private Coroutine currentRotationRoutine;

    private void Start()
    {
        if (pointLight != null)
            pointLight.color = Color.red;
    }

    private void Update()
    {
        bool agentNearby = CheckForAgents();

        // ----------------- OPEN -----------------
        if (agentNearby && !isHandleOpened)
        {
            isHandleOpened = true;

            if (isFlipflopped)
                gate.activeHandles++;

            gate.OpenLockedGate();

            HandleRotationTo(45f);
            SetLight(Color.green);
        }

        // ----------------- CLOSE -----------------
        else if (!agentNearby && isHandleOpened)
        {
            isHandleOpened = false;

            if (isFlipflopped)
            {
                gate.activeHandles--;


                HandleRotationTo(-45f);
                SetLight(Color.red);

          
                if (gate.activeHandles == 0)
                {
                    gate.CloseLockedGate();
                }
            }
            else
            {
                gate.CloseLockedGate();
                HandleRotationTo(-45f);
                SetLight(Color.red);
            }
        }
    }

    private bool CheckForAgents()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (var hit in hits)
        {
            FlockAgent agent = hit.GetComponent<FlockAgent>();
            if (agent != null && (agent.isStrayed || agent.isAgentMother))
                return true;
        }
        return false;
    }

    private void HandleRotationTo(float targetZAngle)
    {
        if (currentRotationRoutine != null)
            StopCoroutine(currentRotationRoutine);

        if (handleTransform != null)
            currentRotationRoutine = StartCoroutine(RotateHandle(targetZAngle));
    }

    public void SetLight(Color light)
    {
        if (pointLight != null)
            pointLight.color = light;
    }

    private IEnumerator RotateHandle(float targetZ)
    {
        Quaternion startRot = handleTransform.localRotation;

        float fixedX = -180f;
        float fixedY = 0f;
        Quaternion endRot = Quaternion.Euler(fixedX, fixedY, targetZ);

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / rotateDuration;
            handleTransform.localRotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        handleTransform.localRotation = endRot;
        currentRotationRoutine = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
