// CurrentSegmentTrigger.cs
using UnityEngine;

public class CurrentSegmentTrigger : MonoBehaviour
{

    public WaterCurrentZone currentZone;


    public Transform startWaypoint;

    private void OnTriggerEnter(Collider other)
    {
        FlockAgent agent = other.GetComponent<FlockAgent>();

        if (agent != null && currentZone != null)
        {

            bool isEligible = agent.GetStrayedStatus();

            if (isEligible)
            {

                currentZone.StartGuidedFlowFromWaypoint(agent, startWaypoint);
            }
        }
    }
}