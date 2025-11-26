using System.Collections.Generic;
using UnityEngine;
using static ChildFishBehaviorSystem;

public class FlockAgent : MonoBehaviour
{
    [Header("Agent Settings")]
    public bool isAgentMother = false;          // Whether this agent is the "mother" controlling the flock
    public float dangerFleeSpeed = 2f;          // Base flee speed when reacting to danger
    public float currentFleeSpeed = 2f;         // Current movement speed (can change due to freeze)
    public float smoothTurn = 3f;               // How fast the agent rotates toward movement direction

    public float zoneBorderMargin = 2f;         // Distance from zone edge to start avoidance
    public float zoneBorderAvoidStrength = 0.002f; // Strength of border avoidance force

    
    public LayerMask obstacleMask;
    public float obstacleAvoidDistance = 2f;
    public float obstacleAvoidStrength = 1f;

    private ChildFishBehaviorSystem childBehavior;  // Reference to child fish behavior (if not mother)
    private FlockManager flockManager;              // Reference to flock manager (if mother)
    private Vector3 moveDir = Vector3.zero;         // Current movement direction

    private bool shouldApplyDispersionForce = false; // Flag to trigger initial dispersion
    private Vector3 dispersionVelocity = Vector3.zero; // Extra velocity applied by dispersion
    private bool isAgentFreezed = false;            // Freeze state for mother agent

    public bool isStrayed;                          // Whether agent is strayed from flock
    private bool isImprisoned;                      // Whether agent is imprisoned (cannot move freely)
    private bool isJustStrayed = true;              // Flag to initialize strayed position
    private bool isReachedToMaxRange = false;       // Tracks if strayed agent has reached max range
    private Vector3 beginningStrayedPos;            // Position where strayed agent started


    private bool isGuidedByCurrent = false; // Guid By Current

    private void Start()
    {
        // Cache components depending on agent type
        if (isAgentMother) flockManager = GetComponent<FlockManager>();
        else childBehavior = GetComponent<ChildFishBehaviorSystem>();

        currentFleeSpeed = dangerFleeSpeed;
    }

    /// <summary>
    /// Determines whether this agent should react independently to danger or scatter
    /// </summary>
    private bool ShouldBeIndependent()
    {
        if (isGuidedByCurrent) return false;
        if (isAgentMother) return true;

        isStrayed = childBehavior != null && childBehavior.isStrayed;
        isImprisoned = childBehavior != null && childBehavior.isImprisoned;

        if (isStrayed && childBehavior.initialDispersion)
        {
            shouldApplyDispersionForce = true;
            childBehavior.initialDispersion = false;
        }

        return isStrayed && !isImprisoned;
    }

    /// <summary>
    /// Freeze mother agent's movement
    /// </summary>
    public void FreezeFlockMother()
    {
        if (isAgentMother && !isAgentFreezed)
        {
            currentFleeSpeed = 0f;
            isAgentFreezed = true;
        }
    }

    /// <summary>
    /// Unfreeze mother agent
    /// </summary>
    public void UnfreezeFlockMother()
    {
        if (isAgentMother && isAgentFreezed)
        {
            currentFleeSpeed = dangerFleeSpeed;
            isAgentFreezed = false;
        }
    }

    /// <summary>
    /// Reacts to danger waves by accumulating flee vectors from all danger points
    /// </summary>
    public void ReactToDangerWaveDynamic(List<(Vector3 position, float radius, float timer)> dangerPoints, BoxCollider zone)
    {
        if (!ShouldBeIndependent()) return;

        Vector3 fleeDir = Vector3.zero;
        Vector3 pos = transform.position;

        foreach (var dp in dangerPoints)
        {
            Vector3 flatPos = new Vector3(pos.x, 0f, pos.z);
            Vector3 flatDanger = new Vector3(dp.position.x, 0f, dp.position.z);
            float dist = Vector3.Distance(flatPos, flatDanger);

            if (dist < dp.radius)
            {
                if (isAgentFreezed) UnfreezeFlockMother();

                Vector3 away = (flatPos - flatDanger).normalized;
                float intensity = Mathf.Lerp(1f, 0f, dist / dp.radius);
                fleeDir += away * intensity;
            }
        }

        // Add zone border avoidance to flee direction
        fleeDir += GetBorderAvoidance(zone, pos) * zoneBorderAvoidStrength;

        // Add avoidance for internal obstacles
        fleeDir += GetInternalObstacleAvoidance();

        UpdateMoveDirection(fleeDir);
    }

    /// <summary>
    /// Reacts to scatter waves, similar to danger waves but may trigger mother to stray all fish
    /// </summary>
    public void ReactToScatterWaveDynamic(List<(Vector3 position, float radius, float timer)> scatterPoints, BoxCollider zone)
    {
        if (!ShouldBeIndependent()) return;

        Vector3 fleeDir = Vector3.zero;
        Vector3 pos = transform.position;

        foreach (var sp in scatterPoints)
        {
            Vector3 flatPos = new Vector3(pos.x, 0f, pos.z);
            Vector3 flatScatter = new Vector3(sp.position.x, 0f, sp.position.z);
            float dist = Vector3.Distance(flatPos, flatScatter);

            if (dist < sp.radius)
            {
                Vector3 away = (flatPos - flatScatter).normalized;
                float intensity = Mathf.Lerp(1f, 0f, dist / sp.radius);
                fleeDir += away * intensity;

                if (isAgentMother) flockManager.ForceAllFishToStray();
            }
        }

        // Add zone border avoidance to flee direction
        fleeDir += GetBorderAvoidance(zone, pos) * zoneBorderAvoidStrength;

        // Add avoidance for internal obstacles
        fleeDir += GetInternalObstacleAvoidance();

        UpdateMoveDirection(fleeDir);
    }

    /// <summary>
    /// Updates move direction considering flee vectors and merging behavior
    /// </summary>
    private void UpdateMoveDirection(Vector3 fleeDir)
    {
        if (fleeDir != Vector3.zero)
            moveDir = Vector3.Lerp(moveDir, fleeDir.normalized, Time.deltaTime * smoothTurn);

        if (!isAgentMother && childBehavior != null && childBehavior.isStrayed)
            moveDir = Vector3.Lerp(moveDir, Vector3.zero, Time.deltaTime);
    }

    private void Update()
    {
        if (!ShouldBeIndependent()) return;

        Vector3 currentMoveDir = moveDir;
        float currentSpeed = currentFleeSpeed;

        ApplyDispersionForce();

        currentMoveDir += dispersionVelocity;
        dispersionVelocity = Vector3.Lerp(dispersionVelocity, Vector3.zero, Time.deltaTime * 3f);

        if (currentMoveDir.sqrMagnitude <= 0.001f) return;

        HandleStrayedTracking();
        MoveAndRotate(currentMoveDir, currentSpeed);
    }

    /// <summary>
    /// Apply initial dispersion force when agent just strays
    /// </summary>
    private void ApplyDispersionForce()
    {
        if (!shouldApplyDispersionForce || childBehavior == null)
            return;

        Vector3 away = (transform.position - FlockManager.instance.transform.position).normalized;
        away.y = 0f;
        Vector3 rnd = Random.insideUnitSphere; rnd.y = 0f;
        Vector3 dispersionDir = (away + rnd).normalized;

        // Use multiplier already computed by Stray()
        dispersionVelocity = dispersionDir * (childBehavior.initialDispersionForce * childBehavior.currentDispersionMultiplier);
        moveDir = dispersionDir;

        shouldApplyDispersionForce = false;
    }


    /// <summary>
    /// Track initial strayed position and mark when max range reached
    /// </summary>
    private void HandleStrayedTracking()
    {
        if (!isStrayed || !isJustStrayed) return;

        beginningStrayedPos = transform.position;
        isJustStrayed = false;
        isReachedToMaxRange = true;

        if (Vector3.Distance(transform.position, beginningStrayedPos) > 2f && isReachedToMaxRange)
            isReachedToMaxRange = false;
    }

    /// <summary>
    /// Moves the agent and rotates it smoothly toward movement direction
    /// </summary>
    private void MoveAndRotate(Vector3 dir, float speed)
    {
        Vector3 pos = transform.position + (dir * speed * Time.deltaTime);
        pos = ClampToZone(pos);
        transform.position = pos;

        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
        if (flatDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * smoothTurn);
        }
    }

    /// <summary>
    /// Calculates a vector to avoid the edges of the zone
    /// </summary>
    private Vector3 GetBorderAvoidance(BoxCollider zone, Vector3 pos)
    {
        Vector3 center = zone.bounds.center;
        Vector3 extents = zone.bounds.extents;
        Vector3 avoid = Vector3.zero;

        float minX = center.x - extents.x;
        float maxX = center.x + extents.x;
        float minZ = center.z - extents.z;
        float maxZ = center.z + extents.z;

        float distLeft = pos.x - minX;
        float distRight = maxX - pos.x;
        float distFront = pos.z - minZ;
        float distBack = maxZ - pos.z;

        if (distLeft < zoneBorderMargin)
            avoid += Vector3.right * Mathf.Exp(-(distLeft / zoneBorderMargin) * 3f);

        if (distRight < zoneBorderMargin)
            avoid += Vector3.left * Mathf.Exp(-(distRight / zoneBorderMargin) * 3f);

        if (distFront < zoneBorderMargin)
            avoid += Vector3.forward * Mathf.Exp(-(distFront / zoneBorderMargin) * 3f);

        if (distBack < zoneBorderMargin)
            avoid += Vector3.back * Mathf.Exp(-(distBack / zoneBorderMargin) * 3f);

        // Force XZ only — no vertical steering
        avoid.y = 0f;

        return avoid == Vector3.zero ? Vector3.zero : avoid.normalized;
    }


    // Cast a ray forward to detect obstacles inside the pool
    // If an obstacle is close, reflect movement direction away from it
    private Vector3 GetInternalObstacleAvoidance()
    {
        if (Physics.Raycast(transform.position, transform.forward, out var hit, obstacleAvoidDistance, obstacleMask))
        {
            Vector3 reflect = Vector3.Reflect(transform.forward, hit.normal);

            // Force XZ only
            reflect.y = 0f;

            return reflect.normalized * obstacleAvoidStrength;
        }

        return Vector3.zero;
    }


    /// <summary>
    /// Enters the guided movement state (overrides normal flock/danger behavior)
    /// </summary>
    public void EnterGuidedFlow()
    {
        if (flockManager != null && isAgentMother) {
            flockManager.ForceAllFishSoftStray();
        }
        isGuidedByCurrent = true;
    }

    /// <summary>
    /// Exits the guided movement state and restores normal behavior
    /// </summary>
    public void ExitGuidedFlow()
    {
        isGuidedByCurrent = false;
    }

    /// <summary>
    /// Checks the current strayed status directly from the underlying behavior system.
    /// </summary>
    public bool GetStrayedStatus()
    {

        if (isAgentMother) return true;

        if (childBehavior != null)
        {
            return childBehavior.isStrayed && !isImprisoned && !childBehavior.isPufferFish;
        }
        return false;
    }

    /// <summary>
    /// Clamps agent's position within the bounds of the zone
    /// </summary>
    private Vector3 ClampToZone(Vector3 pos)
    {
        var zone = FlockAreaManager.Instance.zone;
        Vector3 center = zone.bounds.center;
        Vector3 extents = zone.bounds.extents;

        pos.x = Mathf.Clamp(pos.x, center.x - extents.x + 0.1f, center.x + extents.x - 0.1f);
        pos.z = Mathf.Clamp(pos.z, center.z - extents.z + 0.1f, center.z + extents.z - 0.1f);

        return pos;
    }
}
