using UnityEngine;

public class FleeBehaviour
{
    private readonly FlockManager flock;

    public FleeBehaviour(FlockManager flockManager)
    {
        flock = flockManager;
    }

    // Check fleeing conditions and return whether fish is fleeing + desired direction
    public bool CheckFleeing(ChildFishBehaviorSystem fish, out Vector3 desiredDir)
    {
        desiredDir = Vector3.zero;

        Bounds bounds = new Bounds(flock.transform.position, flock.flockBounds * 2f);

        // 1) Hard out-of-bounds (fish fully crossed the border)
        if (!bounds.Contains(fish.transform.position))
        {
            desiredDir = (flock.transform.position - fish.transform.position).normalized;
            return true;
        }

        // 2) Soft pressure near border (fish getting too close)
        float borderPadding = 1.5f;
        Bounds innerBounds = new Bounds(flock.transform.position, flock.flockBounds * 2f - Vector3.one * borderPadding);

        if (!innerBounds.Contains(fish.transform.position))
        {
            desiredDir = (flock.transform.position - fish.transform.position).normalized;
            return true;
        }

        // 3) Obstacle raycast
        if (Physics.Raycast(fish.transform.position, fish.transform.forward, out RaycastHit hit, fish.sensorDistance))
        {
            Debug.DrawRay(fish.transform.position, fish.transform.forward * fish.sensorDistance, Color.red);
            desiredDir = Vector3.Reflect(fish.transform.forward, hit.normal);
            return true;
        }

        return false;
    }

}
