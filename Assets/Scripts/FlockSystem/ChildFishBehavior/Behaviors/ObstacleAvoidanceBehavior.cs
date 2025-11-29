using UnityEngine;

/// <summary>
/// Obstacle avoidance with strict movement limits to prevent wall penetration
/// </summary>
public class ObstacleAvoidanceBehavior
{
    private readonly float sensorRange;
    private readonly LayerMask mask;
    private readonly Transform motherTransform;
    private const float sphereRadiusFallback = 0.12f;
    private const float safeMargin = 0.15f; // Even larger safe margin

    // Mother-seeking turn settings
    private const float turnToMotherDistanceThreshold = 0.6f; // Reduced threshold
    private const float turnToMotherCooldown = 1.5f;
    private float lastTurnToMotherTime = -10f;
    private bool isTurningToMother = false;
    private Vector3 turnToMotherDirection = Vector3.zero;

    public ObstacleAvoidanceBehavior(float range, LayerMask obstacleMask, Transform mother)
    {
        sensorRange = range;
        mask = obstacleMask;
        motherTransform = mother;
    }

    /// <summary>
    /// Strict avoidance that prevents any wall penetration
    /// </summary>
    public bool CheckAvoidance(Transform fish, out Vector3 steerDir, out float maxMove)
    {
        steerDir = Vector3.zero;
        maxMove = float.PositiveInfinity;

        Vector3 pos = fish.position;
        Vector3 forward = fish.forward;
        Vector3 right = fish.right;
        forward.y = 0f;
        forward.Normalize();
        right.y = 0f;
        right.Normalize();

        // Check if we're currently executing a turn to mother
        if (isTurningToMother)
        {
            if (ContinueTurnToMother(fish, out steerDir, out maxMove))
            {
                return true;
            }
            else
            {
                isTurningToMother = false;
            }
        }

        // Check forward obstacle with multiple detection points
        float closestDistance = GetClosestObstacleDistance(fish, forward);

        if (closestDistance >= sensorRange)
        {
            return false; // No obstacle detected
        }

        // STRICT: No movement if too close to wall
        if (closestDistance <= safeMargin)
        {
            maxMove = 0f;
            steerDir = GetImmediateTurnDirection(fish, forward, right);
            return true;
        }

        // Limited movement based on distance
        maxMove = Mathf.Max(0f, closestDistance - safeMargin);

        // Check if conditions are met for turning toward mother
        if (ShouldTurnToMother(fish, forward, closestDistance))
        {
            StartTurnToMother(fish, out steerDir);
            return true;
        }

        // Normal avoidance
        if (NormalAvoidance(fish, pos, forward, right, out steerDir))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Get the closest obstacle distance using multiple sensors
    /// </summary>
    private float GetClosestObstacleDistance(Transform fish, Vector3 forward)
    {
        Vector3 pos = fish.position;
        float closestDistance = float.PositiveInfinity;

        // Check multiple directions
        Vector3[] checkDirections = {
            forward,
            Quaternion.Euler(0, 30f, 0) * forward,
            Quaternion.Euler(0, -30f, 0) * forward,
            Quaternion.Euler(0, 15f, 0) * forward,
            Quaternion.Euler(0, -15f, 0) * forward
        };

        foreach (Vector3 dir in checkDirections)
        {
            float distance = GetRaycastDistance(fish, pos, dir);
            if (distance < closestDistance)
            {
                closestDistance = distance;
            }
        }

        return closestDistance;
    }

    /// <summary>
    /// Get immediate turn direction when very close to wall
    /// </summary>
    private Vector3 GetImmediateTurnDirection(Transform fish, Vector3 forward, Vector3 right)
    {
        // When too close, immediately turn away using mother direction or clearance
        if (motherTransform != null)
        {
            Vector3 toMother = (motherTransform.position - fish.position).normalized;
            float dotWithRight = Vector3.Dot(toMother, right);

            if (dotWithRight > 0)
                return right;
            else
                return -right;
        }

        // Fallback: check which side has more clearance
        float leftClearance = GetRaycastDistance(fish, fish.position, -right);
        float rightClearance = GetRaycastDistance(fish, fish.position, right);

        return (leftClearance > rightClearance) ? -right : right;
    }

    /// <summary>
    /// Check if turn to mother should be triggered
    /// </summary>
    private bool ShouldTurnToMother(Transform fish, Vector3 forward, float closestDistance)
    {
        if (motherTransform == null) return false;

        // Cooldown check
        if (Time.time - lastTurnToMotherTime < turnToMotherCooldown)
            return false;

        // Trigger turn when getting close to wall
        if (closestDistance < turnToMotherDistanceThreshold)
            return true;

        // Check if we're heading away from mother
        Vector3 toMother = (motherTransform.position - fish.position).normalized;
        float angleToMother = Vector3.Angle(forward, toMother);

        return angleToMother > 90f && closestDistance < sensorRange * 0.5f;
    }

    /// <summary>
    /// Start turning toward mother maneuver
    /// </summary>
    private void StartTurnToMother(Transform fish, out Vector3 steerDir)
    {
        isTurningToMother = true;
        lastTurnToMotherTime = Time.time;

        if (motherTransform != null)
        {
            Vector3 toMother = (motherTransform.position - fish.position).normalized;
            turnToMotherDirection = toMother;
            turnToMotherDirection.y = 0f;
            turnToMotherDirection.Normalize();
        }
        else
        {
            turnToMotherDirection = -fish.forward;
        }

        steerDir = turnToMotherDirection;
    }

    /// <summary>
    /// Continue executing turn to mother
    /// </summary>
    private bool ContinueTurnToMother(Transform fish, out Vector3 steerDir, out float maxMove)
    {
        steerDir = turnToMotherDirection;

        // Check current obstacle distance
        float closestDistance = GetClosestObstacleDistance(fish, fish.forward);

        // STRICT: No forward movement during turn if close to walls
        if (closestDistance <= safeMargin * 1.5f)
        {
            maxMove = 0f;
        }
        else
        {
            maxMove = Mathf.Max(0f, closestDistance - safeMargin);
        }

        if (motherTransform != null)
        {
            Vector3 toMother = (motherTransform.position - fish.position).normalized;
            float angleToMother = Vector3.Angle(fish.forward, toMother);

            // Complete turn when reasonably facing mother
            if (angleToMother < 45f)
            {
                return false;
            }

            // Update turn direction
            turnToMotherDirection = Vector3.RotateTowards(
                turnToMotherDirection,
                toMother,
                Mathf.Deg2Rad * 180f * Time.deltaTime,
                0f
            );
            steerDir = turnToMotherDirection;
        }
        else
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Normal avoidance
    /// </summary>
    private bool NormalAvoidance(Transform fish, Vector3 pos, Vector3 forward, Vector3 right, out Vector3 steerDir)
    {
        steerDir = Vector3.zero;

        // Check left and right sides
        float leftClearance = GetSideClearance(fish, pos, forward, right, -1);
        float rightClearance = GetSideClearance(fish, pos, forward, right, 1);

        // Get direction to mother for bias
        Vector3 toMother = motherTransform != null ?
            (motherTransform.position - pos).normalized : Vector3.zero;

        // Choose turn direction
        Vector3 primaryTurnDir = ChooseTurnDirectionWithMotherBias(
            leftClearance, rightClearance, right, toMother);

        steerDir = primaryTurnDir;

        return true;
    }

    /// <summary>
    /// Choose turn direction with bias toward mother
    /// </summary>
    private Vector3 ChooseTurnDirectionWithMotherBias(float leftClearance, float rightClearance,
        Vector3 right, Vector3 toMother)
    {
        if (motherTransform != null)
        {
            float dotWithRight = Vector3.Dot(toMother, right);

            if (dotWithRight > 0.1f && rightClearance > 0.3f)
                return right;
            else if (dotWithRight < -0.1f && leftClearance > 0.3f)
                return -right;
        }

        // Fallback to clearance-based decision
        if (leftClearance > rightClearance)
            return -right;
        else
            return right;
    }

    /// <summary>
    /// Get clearance on specified side (-1 for left, 1 for right)
    /// </summary>
    private float GetSideClearance(Transform fish, Vector3 pos, Vector3 forward, Vector3 right, int side)
    {
        Vector3 sideDirection = (forward + right * side * 0.7f).normalized;
        float maxClearance = 0f;

        float[] angles = { 30f, 45f, 60f };

        foreach (float angle in angles)
        {
            Vector3 checkDir = Quaternion.Euler(0, angle * side, 0) * forward;
            float distance = GetRaycastDistance(fish, pos, checkDir);
            maxClearance = Mathf.Max(maxClearance, distance);
        }

        Vector3 directSide = (side > 0) ? right : -right;
        float sideDistance = GetRaycastDistance(fish, pos, directSide);
        maxClearance = Mathf.Max(maxClearance, sideDistance);

        return maxClearance;
    }

    /// <summary>
    /// Get distance from raycast in specified direction
    /// </summary>
    private float GetRaycastDistance(Transform fish, Vector3 pos, Vector3 direction)
    {
        Vector3 originBase = pos + Vector3.up * 0.08f;

        if (Physics.Raycast(originBase, direction, out RaycastHit hit, sensorRange, mask))
        {
            return hit.distance;
        }

        return sensorRange;
    }
}