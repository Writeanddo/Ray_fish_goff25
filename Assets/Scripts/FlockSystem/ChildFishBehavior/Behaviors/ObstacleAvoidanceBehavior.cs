using UnityEngine;

public class ObstacleAvoidanceBehavior
{
    private readonly float sensorRange;
    private readonly LayerMask mask;

    public ObstacleAvoidanceBehavior(float range, LayerMask obstacleMask)
    {
        sensorRange = range;
        mask = obstacleMask;
    }

    // Returns true if avoidance needed + output direction
    public bool CheckAvoidance(Transform fish, out Vector3 steerDir)
    {
        steerDir = Vector3.zero;

        RaycastHit hit;
        if (Physics.Raycast(fish.position, fish.forward, out hit, sensorRange, mask))
        {
            // reflect gives a bounce; we soften it for steering feel
            Vector3 reflectDir = Vector3.Reflect(fish.forward, hit.normal);

            steerDir = Vector3.Lerp(fish.forward, reflectDir, 0.7f);
            return true;
        }

        return false;
    }
}
