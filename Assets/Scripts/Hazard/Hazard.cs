using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        FlockAgent agent = other.GetComponent<FlockAgent>();
        if (agent == null) return;

        Debug.Log("Trigger");
        if (agent.isAgentMother)
        {
            FlockManager manager = agent.GetComponent<FlockManager>();
            if (manager != null)
            {
                manager.ForceAllFishToStray();
            }
        }
        else
        {
            ChildFishBehaviorSystem fishBehavior = agent.GetComponent<ChildFishBehaviorSystem>();
            if (fishBehavior != null && !fishBehavior.isStrayed)
            {
                fishBehavior.Stray();
            }
        }
    }
}
