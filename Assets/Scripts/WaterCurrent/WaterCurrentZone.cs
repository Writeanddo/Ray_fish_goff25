using UnityEngine;
using System.Collections.Generic;

public class WaterCurrentZone : MonoBehaviour
{
    [Header("Flow Settings")]
    public Transform[] waypoints;
    public float flowSpeed = 5f;
    public float waypointTolerance = 0.5f;
    public float turnSmoothness = 5f;

    private Dictionary<FlockAgent, int> activeAgents = new Dictionary<FlockAgent, int>();


    public void StartGuidedFlowFromWaypoint(FlockAgent agent, Transform startPoint)
    {
      
        if (activeAgents.ContainsKey(agent) || waypoints.Length == 0)
        {
            return;
        }

        int startIndex = -1;
        for (int i = 0; i < waypoints.Length; i++)
        {

            if (waypoints[i] == startPoint)
            {
                startIndex = i;
                break;
            }
        }

        if (startIndex != -1)
        {
            agent.EnterGuidedFlow();
            activeAgents.Add(agent, startIndex);
        }

    }
    private void Update()
    {
        List<FlockAgent> agentsToRemove = new List<FlockAgent>();

        foreach (var pair in new Dictionary<FlockAgent, int>(activeAgents))
        {
            FlockAgent agent = pair.Key;
            int currentWaypointIndex = pair.Value;

            if (currentWaypointIndex < waypoints.Length)
            {
              
                Vector3 targetPosition = waypoints[currentWaypointIndex].position;
                Vector3 direction = (targetPosition - agent.transform.position);

                Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z).normalized;

                agent.transform.position = Vector3.MoveTowards(
                    agent.transform.position,
                    targetPosition,
                    flowSpeed * Time.deltaTime
                );

                if (flatDirection.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(flatDirection, Vector3.up);
                    agent.transform.rotation = Quaternion.Slerp(agent.transform.rotation, targetRot, Time.deltaTime * turnSmoothness);
                }

    
                if (Vector3.Distance(agent.transform.position, targetPosition) < waypointTolerance)
                {
                    activeAgents[agent] = currentWaypointIndex + 1; 
                }
            }
            else
            {
                agentsToRemove.Add(agent);
                agent.ExitGuidedFlow(); 
            }
        }

        foreach (var agent in agentsToRemove)
        {
            activeAgents.Remove(agent);
        }
    }
}