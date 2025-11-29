using UnityEngine;

public class ChildFishBehaviorSystem : MonoBehaviour
{
    [Header("Flock & Sensor Settings")]
    public float sensorDistance = 1f;
    public float strayedRadius = 2f;

    [Header("Stray Behavior Settings")]
    public float initialDispersionForce = 2f;
    public float minDistanceToMerge = 2f;

    // Timer fields for detecting long-distance stray
    [Header("Stray Timer Settings")]
    public float strayCheckDuration = 3f;   // seconds required to trigger soft stray
    public float distanceTimer = 0f;
    public float distanceFromMotherToStray = 6f;
    // Reference to mother
    public Transform motherTransform;

    public Animator anim; 
    float speed;
    float animCycleOffset;

    bool fleeing = false;
    public bool mergeGuardActive = false;
    
    [HideInInspector] public bool initialDispersion = false;

    public bool isStrayed = false;
    public bool isImprisoned = false;
    public bool isPufferFish = false;
    // Behaviours
    FlockingBehaviour flocking;
    FleeBehaviour flee;
    StrayMergeBehavior strayMerge;
    ObstacleAvoidanceBehavior obstacleAvoidance;
    public float turnScalar = 80f;

    // Stray Configs
    public enum StrayType
    {
        Soft,   // Little or no initial push
        Hard    // Strong initial push
    }

    public StrayType strayType = StrayType.Hard;

    // Temporary override for next stray, triggered by mother
    public bool forceSoftStray = false;

    public float softDispersionMultiplier = 0f;   // Soft stray push
    public float hardDispersionMultiplier = 0.3f;   // Hard stray push


    // This is used by FlockAgent
    [HideInInspector] public float currentDispersionMultiplier = 1f;

    public LayerMask obstacleMask;

    void Start()
    {
        anim = GetComponent<Animator>();
        var flock = FlockManager.instance;

        speed = Random.Range(flock.minSpeed, flock.maxSpeed);
        animCycleOffset = Random.Range(0f, 1f);

        flocking = new FlockingBehaviour(flock);
        flee = new FleeBehaviour(flock);
        strayMerge = new StrayMergeBehavior(flock);
        obstacleAvoidance = new ObstacleAvoidanceBehavior(sensorDistance, obstacleMask,motherTransform);

        motherTransform = flock.transform;   // assuming flockManager is on the mother fish

    }


    void Update()
    {
        CheckStrayFromMother();

        if (isStrayed)
        {
            strayMerge.CheckMergeBack(this);
            return;
        }

        var flock = FlockManager.instance;

        // --- 1) Strict Obstacle Avoidance ---
        if (obstacleAvoidance.CheckAvoidance(transform, out Vector3 avoidDir, out float maxMove))
        {
            RotateTowards(avoidDir);

            // CRITICAL: Strictly respect maxMove to prevent wall penetration
            float moveAmount = Mathf.Min(speed * Time.deltaTime, maxMove);
            if (moveAmount > 0f)
            {
                transform.Translate(Vector3.forward * moveAmount);
            }
            // If moveAmount is 0, fish will only rotate without moving forward
            return;
        }

        // --- 2) Flee ---
        bool fleeing = flee.CheckFleeing(this, out Vector3 fleeDir);
        if (fleeing)
        {
            // Even when fleeing, check obstacles first
            if (obstacleAvoidance.CheckAvoidance(transform, out Vector3 preAvoidDir, out float preMax))
            {
                RotateTowards(preAvoidDir);
                float moveAmount = Mathf.Min(speed * Time.deltaTime * 0.8f, preMax);
                if (moveAmount > 0f)
                    transform.Translate(Vector3.forward * moveAmount);
                return;
            }

            RotateTowards(fleeDir);
            float fleeMove = Mathf.Min(speed * Time.deltaTime * 0.8f, sensorDistance * 0.3f);
            transform.Translate(Vector3.forward * fleeMove);
            return;
        }

        // --- 3) Flocking ---
        if (Random.value < 0.25f)
            flocking.ApplyRules(this);

        if (Random.value < 0.1f)
            speed = Random.Range(flock.minSpeed, flock.maxSpeed);

        // Normal movement with obstacle check
        float normalMove = speed * Time.deltaTime;
        transform.Translate(Vector3.forward * normalMove);
    }


    public void CheckStrayFromMother()
    {
        if (motherTransform == null || isStrayed) return;

        // Distance to mother
        float dist = Vector3.Distance(transform.position, motherTransform.position);

        // If distance exceeds the allowed radius, accumulate time
        if (dist > distanceFromMotherToStray)
        {
            // Increase timer
            distanceTimer += Time.deltaTime;

            // If the fish has been too far for long enough => soft stray
            if (distanceTimer >= strayCheckDuration)
            {
                SoftStray();  // triggers gentle stray separation
                distanceTimer = 0f; // reset so it doesn't spam
            }
        }
        else
        {
            // If fish comes back closer before timer finishes, reset
            distanceTimer = 0f;
        }
    }

    public void RotateTowards(Vector3 dir)
    {
        if (dir == Vector3.zero) return;

        Quaternion target = Quaternion.LookRotation(dir, Vector3.up);
        // limit rotation speed per frame to avoid huge instant turns causing weird probes
        float maxAnglePerSec = FlockManager.instance.rotationSpeed * turnScalar; // tune this scalar as needed
        float maxAngleThisFrame = maxAnglePerSec * Time.deltaTime;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxAngleThisFrame);
    }


    // Exposed to FlockingBehaviour
    public float GetSpeed() => speed;
    public void SetSpeed(float s) => speed = s;

    [ContextMenu("Force Stray Fish (Debug)")]
    [ContextMenu("Force Stray Fish (Debug)")]
    public void Stray()
    {
        Debug.Log("Forceeeee" + forceSoftStray);
        isStrayed = true;
        initialDispersion = true;
        mergeGuardActive = true;

        // Determine which stray type to use for THIS stray
        StrayType finalStray;

        // One-shot override from mother
        if (forceSoftStray)
        {

            finalStray = StrayType.Soft;

            // Consume override
            forceSoftStray = false;
        }
        else
        {
            finalStray = strayType;   // fish’s default type
        }
        // Save final stray intensity for FlockAgent to read
        currentDispersionMultiplier =
            finalStray == StrayType.Soft ? softDispersionMultiplier : hardDispersionMultiplier;
        FlockManager.instance.RemoveFishFromFishListIfExists(gameObject);

        // Play Puff Animation if Fish Type is Puffer
        if(isPufferFish)
        {
            anim.SetBool("IsPuffing",true);
        }
    }
    public void SoftStray()
    {
        isStrayed = true;
        initialDispersion = true;
        mergeGuardActive = true;

        currentDispersionMultiplier = softDispersionMultiplier;
        FlockManager.instance.RemoveFishFromFishListIfExists(gameObject);
    }


}
