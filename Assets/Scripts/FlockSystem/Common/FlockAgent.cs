using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static ChildFishBehaviorSystem;

public class FlockAgent : MonoBehaviour
{
    [Header("Agent Settings")]
    public bool isAgentMother = false;  
    public float dangerFleeSpeed = 2f;   
    public float currentFleeSpeed = 2f;   
    public float smoothTurn = 3f;             

    public float zoneBorderMargin = 2f;       
    public float zoneBorderAvoidStrength = 0.002f; 

    
    public LayerMask obstacleMask;
    public float obstacleAvoidDistance = 2f;
    public float obstacleAvoidStrength = 1f;

    private ChildFishBehaviorSystem childBehavior;
    private FlockManager flockManager;           
    private Vector3 moveDir = Vector3.zero;       

    private bool shouldApplyDispersionForce = false;
    private Vector3 dispersionVelocity = Vector3.zero;
    private bool isAgentFreezed = false;      

    public bool isStrayed;           
    private bool isImprisoned;               
    private bool isJustStrayed = true;              
    private bool isReachedToMaxRange = false;      
    private Vector3 beginningStrayedPos;            


    private bool isGuidedByCurrent = false;


    [Header("Agent Animation Settings")]
    public Animator anim;
    private void Start()
    {
     
        if (isAgentMother) flockManager = GetComponent<FlockManager>();
        else childBehavior = GetComponent<ChildFishBehaviorSystem>();

        currentFleeSpeed = dangerFleeSpeed;
    }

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

    public void FreezeFlockMother()
    {
        if (isAgentMother && !isAgentFreezed)
        {
            currentFleeSpeed = 0f;
            isAgentFreezed = true;
        }
    }

    public void UnfreezeFlockMother()
    {
        if (isAgentMother && isAgentFreezed)
        {
            currentFleeSpeed = dangerFleeSpeed;
            isAgentFreezed = false;
        }
    }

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

        fleeDir += GetBorderAvoidance(zone, pos) * zoneBorderAvoidStrength;

        Vector3 obstacleAvoid = GetInternalObstacleAvoidance();
        fleeDir += obstacleAvoid * 3f;
        UpdateMoveDirection(fleeDir);
    }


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


        fleeDir += GetBorderAvoidance(zone, pos) * zoneBorderAvoidStrength;


        Vector3 obstacleAvoid = GetInternalObstacleAvoidance();
        fleeDir += obstacleAvoid * 3f;
        UpdateMoveDirection(fleeDir);
    }


    private void UpdateMoveDirection(Vector3 fleeDir)
    {
        if (fleeDir != Vector3.zero)
            moveDir = Vector3.Lerp(moveDir, fleeDir.normalized, Time.deltaTime * smoothTurn);

        Vector3 obstacleAvoid = GetInternalObstacleAvoidance();
        if (obstacleAvoid != Vector3.zero)
            moveDir = Vector3.Lerp(moveDir, obstacleAvoid.normalized, Time.deltaTime * smoothTurn * 2f);

    
     
            moveDir = Vector3.Lerp(moveDir, Vector3.zero, Time.deltaTime);
            if( anim != null)
            {
            anim.SetFloat("Speed", moveDir.sqrMagnitude);
            }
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
        Debug.Log("currenMovDir: " + currentMoveDir.sqrMagnitude);
    }


    private void ApplyDispersionForce()
    {
        if (!shouldApplyDispersionForce || childBehavior == null)
            return;

        Vector3 away = (transform.position - FlockManager.instance.transform.position).normalized;
        away.y = 0f;
        Vector3 rnd = Random.insideUnitSphere; rnd.y = 0f;
        Vector3 dispersionDir = (away + rnd).normalized;


        dispersionVelocity = dispersionDir * (childBehavior.initialDispersionForce * childBehavior.currentDispersionMultiplier);
        moveDir = dispersionDir;

        shouldApplyDispersionForce = false;
    }


    private void HandleStrayedTracking()
    {
        if (!isStrayed || !isJustStrayed) return;

        beginningStrayedPos = transform.position;
        isJustStrayed = false;
        isReachedToMaxRange = true;

        if (Vector3.Distance(transform.position, beginningStrayedPos) > 2f && isReachedToMaxRange)
            isReachedToMaxRange = false;
    }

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

        avoid.y = 0f;

        return avoid == Vector3.zero ? Vector3.zero : avoid.normalized;
    }


    private Vector3 GetInternalObstacleAvoidance()
    {
        Vector3 avoid = Vector3.zero;
        Vector3 pos = transform.position;

        Vector3[] directions = new Vector3[]
        {
        transform.forward,
        (transform.forward + transform.right).normalized,
        (transform.forward - transform.right).normalized,
        (transform.forward + transform.right * 0.5f).normalized,
        (transform.forward - transform.right * 0.5f).normalized
        };

        foreach (var dir in directions)
        {
            if (Physics.Raycast(pos, dir, out RaycastHit hit, obstacleAvoidDistance, obstacleMask))
            {
                Vector3 reflect = Vector3.Reflect(dir, hit.normal);
                reflect.y = 0f;
                avoid += reflect.normalized;
            }
        }

   
        Collider[] obstacles = Physics.OverlapSphere(pos, obstacleAvoidDistance, obstacleMask);
        foreach (var obs in obstacles)
        {
            Vector3 away = (pos - obs.ClosestPoint(pos)).normalized;
            away.y = 0f;
            avoid += away;
        }

    
        if (shouldApplyDispersionForce || dispersionVelocity.sqrMagnitude > 0.001f)
        {
            avoid += dispersionVelocity.normalized * 0.5f;
        }

        return avoid == Vector3.zero ? Vector3.zero : avoid.normalized * obstacleAvoidStrength;
    }


    public void EnterGuidedFlow()
    {
        if (flockManager != null && isAgentMother) {
            flockManager.ForceAllFishSoftStray();
        }
        isGuidedByCurrent = true;
    }


    public void ExitGuidedFlow()
    {
        isGuidedByCurrent = false;
    }

    public bool GetStrayedStatus()
    {

        if (isAgentMother) return true;

        if (childBehavior != null)
        {
            return childBehavior.isStrayed && !isImprisoned && !childBehavior.isPufferFish;
        }
        return false;
    }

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
