using UnityEngine;

public class ChildFishBehaviorSystem : MonoBehaviour
{
    [Header("Flock & Sensor Settings")]
    public float sensorDistance = 1f;
    public float strayedRadius = 2f;

    [Header("Stray Behavior Settings")]
    public float initialDispersionForce = 2f;
    public float minDistanceToMerge = 2f;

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
        obstacleAvoidance = new ObstacleAvoidanceBehavior(sensorDistance, obstacleMask);

    }

    void Update()
    {
        if (isStrayed)
        {
            strayMerge.CheckMergeBack(this);
            return;
        }

        var flock = FlockManager.instance;

        // --- 1) Obstacle Avoidance ---
        if (obstacleAvoidance.CheckAvoidance(transform, out Vector3 avoidDir))
        {
            RotateTowards(avoidDir);
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            return;
        }

        // --- 2) Flee ---
        bool fleeing = flee.CheckFleeing(this, out Vector3 fleeDir);
        if (fleeing)
        {
            RotateTowards(fleeDir);
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            return;
        }

        // --- 3) Flocking ---
        if (Random.value < 0.25f)
            flocking.ApplyRules(this);

        if (Random.value < 0.1f)
            speed = Random.Range(flock.minSpeed, flock.maxSpeed);

        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }


    public void RotateTowards(Vector3 dir)
    {
        if (dir == Vector3.zero) return;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(dir),
            FlockManager.instance.rotationSpeed * Time.deltaTime
        );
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
