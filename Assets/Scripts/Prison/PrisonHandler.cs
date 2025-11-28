using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrisonHandler : MonoBehaviour
{
    public GameObject prisonDoor;
    public bool isPrisonLocked = true;

    [Header("Prisoners List")]
    public List<ChildFishBehaviorSystem> prisoners;

    [Header("Door Settings")]
    public Vector3 openOffset = new Vector3(0f, -0.65f, 0f);
    public float openDuration = 0.5f;
    public GameObject prisonCollider;
    private Vector3 initialPos;
    private bool isOpening = false;

    void Start()
    {
        if (prisonDoor != null)
            initialPos = prisonDoor.transform.localPosition;
    }

    public void UnlockPrison()
    {
        if (isPrisonLocked && !isOpening)
            StartCoroutine(OpenThenRelease());
    }

    IEnumerator OpenThenRelease()
    {
        isOpening = true;

        Vector3 startPos = initialPos;
        Vector3 targetPos = initialPos + openOffset;
        prisonCollider.SetActive(false);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            prisonDoor.transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }


        if (prisoners.Count > 0)
        {
            foreach (var prisoner in prisoners)
            {
                if (prisoner != null)
                    prisoner.isImprisoned = false;  
            }
            prisoners.Clear();
        }

        isPrisonLocked = false;
        isOpening = false;
    }
}
