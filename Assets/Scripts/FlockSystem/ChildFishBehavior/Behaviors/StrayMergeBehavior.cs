using UnityEngine;

public class StrayMergeBehavior
{
    private readonly FlockManager flock;

    public StrayMergeBehavior(FlockManager flockManager)
    {
        flock = flockManager;
    }

    // Check if strayed fish should merge back
    public void CheckMergeBack(ChildFishBehaviorSystem fish)
    {
        float distToFlock = Vector3.Distance(fish.transform.position, flock.transform.position);

        if (fish.mergeGuardActive)
        {
            if (distToFlock >= fish.minDistanceToMerge)
            {
                fish.mergeGuardActive = false;
            }
            else return;
        }

        if (distToFlock <= fish.strayedRadius)
        {
            if (fish.isStrayed && !fish.isImprisoned)
            {
                if (fish.isPufferFish)
                {
                    fish.anim.SetBool("IsPuffing", false);
                }
                fish.isStrayed = false;
                flock.AddFishToFishListIfMissing(fish.gameObject);
                AudioController.Instance.PlaySFX("Merge");
            }
        }
    }
}
