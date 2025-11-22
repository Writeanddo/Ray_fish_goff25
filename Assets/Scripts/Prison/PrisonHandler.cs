using System.Collections.Generic;
using UnityEngine;

public class PrisonHandler : MonoBehaviour
{
    public GameObject prisonDoor;
    public bool isPrisonLocked = true;
    [Header("Prisoners List")]
    public List<ChildFishBehaviorSystem> prisoners;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void UnlockPrison()
    {
        if (isPrisonLocked && prisoners.Count > 0)
        {
            foreach (ChildFishBehaviorSystem prisoner in prisoners)
            {
                if (prisoner != null)
                {
                    prisoner.isImprisoned = false;
                }
            }
            prisoners.Clear();
            isPrisonLocked = false;
            OpenPrisonDoor();
        }
            
    }

    void OpenPrisonDoor()
    {
        prisonDoor.transform.Translate(new Vector3(0f, 0f, -0.5f));
    }
}
