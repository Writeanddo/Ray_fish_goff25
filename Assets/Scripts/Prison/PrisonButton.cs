using UnityEngine;

public class PrisonButton : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public PrisonHandler prison; // reference to the prison object
    public Material unlockedMaterial;   // material to switch to when unlocked

    private void OnTriggerEnter(Collider other)
    {
        FlockManager flockManager = other.GetComponent<FlockManager>();
        if (flockManager == null) return;


        if (prison != null && prison.isPrisonLocked)
        {

            prison.UnlockPrison();


            if (unlockedMaterial != null)
            {
                Renderer rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material = unlockedMaterial;
                }
            }
        }
    }
}
