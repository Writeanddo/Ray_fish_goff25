using UnityEngine;
using System.Collections.Generic;

public class FlockingBehaviour
{
    private readonly FlockManager flock;

    public FlockingBehaviour(FlockManager flockManager)
    {
        flock = flockManager;
    }

    // Apply standard flocking logic
    public void ApplyRules(ChildFishBehaviorSystem fish)
    {
        var fishes = flock.allFishes;
        Vector3 center = Vector3.zero;
        Vector3 avoid = Vector3.zero;
        float accumulatedSpeed = 0f;
        int count = 0;

        foreach (var go in fishes)
        {
            if (go == fish.gameObject) continue;

            float dist = Vector3.Distance(fish.transform.position, go.transform.position);
            if (dist <= flock.neighbourDist)
            {
                center += go.transform.position;
                count++;

                if (dist < 1f)
                    avoid += (fish.transform.position - go.transform.position);

                accumulatedSpeed += go.GetComponent<ChildFishBehaviorSystem>().GetSpeed();
            }
        }

        if (count == 0) return;

        center = center / count + (flock.internalFlockTarget - fish.transform.position);
        fish.SetSpeed(accumulatedSpeed / count);

        Vector3 finalDir = (center + avoid) - fish.transform.position;
        fish.RotateTowards(finalDir);
    }
}
