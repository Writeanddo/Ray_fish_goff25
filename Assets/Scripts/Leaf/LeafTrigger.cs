using UnityEngine;
using System.Collections;

public class LeafTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        FlockAgent agent = other.GetComponent<FlockAgent>();
        if (agent != null && (agent.isAgentMother || agent.isStrayed))
        {

            agent.FreezeFlockMother();
        }
    }

}
