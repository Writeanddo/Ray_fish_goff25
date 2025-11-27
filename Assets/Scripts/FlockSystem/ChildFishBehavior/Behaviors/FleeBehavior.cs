using UnityEngine;

public class FleeBehaviour
{
    private readonly FlockManager flock;

    public FleeBehaviour(FlockManager flockManager)
    {
        flock = flockManager;
    }

    public bool CheckFleeing(ChildFishBehaviorSystem fish, out Vector3 desiredDir)
    {
        desiredDir = Vector3.zero;

        Bounds outer = new Bounds(flock.transform.position, flock.flockBounds * 2f);
        if (!outer.Contains(fish.transform.position))
        {
            desiredDir = (flock.transform.position - fish.transform.position).normalized;
            return true;
        }

        float padding = 1.2f;
        Bounds inner = new Bounds(flock.transform.position, flock.flockBounds * 2f - Vector3.one * padding);
        if (!inner.Contains(fish.transform.position))
        {
            desiredDir = (flock.transform.position - fish.transform.position).normalized;
            return true;
        }

        // wide sensor (prevents side collision when fleeing)
        Vector3 pos = fish.transform.position;
        Vector3[] dirs =
        {
            fish.transform.forward,
            (fish.transform.forward + fish.transform.right*0.6f).normalized,
            (fish.transform.forward - fish.transform.right*0.6f).normalized
        };

        foreach (var d in dirs)
        {
            if (Physics.Raycast(pos, d, out RaycastHit hit, fish.sensorDistance, fish.obstacleMask))
            {
                Vector3 reflect = Vector3.Reflect(d, hit.normal);
                reflect.y = 0;
                desiredDir = reflect.normalized;
                return true;
            }
        }

        return false;
    }
}
