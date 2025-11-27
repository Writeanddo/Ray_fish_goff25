using UnityEngine;

/// <summary>
/// Obstacle avoidance that only rotates fish to avoid collisions, without pushing back.
/// Returns steer direction and max safe forward distance for this frame.
/// </summary>
public class ObstacleAvoidanceBehavior
{
    private readonly float sensorRange;
    private readonly LayerMask mask;
    private const float sphereRadiusFallback = 0.12f;
    private const float safeMargin = 0.05f;

    public ObstacleAvoidanceBehavior(float range, LayerMask obstacleMask)
    {
        sensorRange = range;
        mask = obstacleMask;
    }

    /// <summary>
    /// Checks obstacles. Returns true if avoidance required.
    /// steerDir: normalized direction to steer to (lateral or around obstacle).
    /// maxMove: max safe forward distance (can still move forward up to this value).
    /// </summary>
    public bool CheckAvoidance(Transform fish, out Vector3 steerDir, out float maxMove)
    {
        steerDir = Vector3.zero;
        maxMove = float.PositiveInfinity;

        Vector3 pos = fish.position;
        Vector3 forward = fish.forward;
        forward.y = 0f;
        forward.Normalize();

        CapsuleCollider cap = fish.GetComponent<CapsuleCollider>();
        RaycastHit hit;
        Vector3 aggregateAvoid = Vector3.zero;
        float nearestDist = float.PositiveInfinity;
        bool anyHit = false;

        if (cap != null)
        {
            // Capsule-based sensing
            Vector3 worldCenter = cap.transform.TransformPoint(cap.center);
            float lossyY = cap.transform.lossyScale.y;
            float lossyXZ = Mathf.Max(cap.transform.lossyScale.x, cap.transform.lossyScale.z);

            float radius = cap.radius * lossyXZ;
            float halfHeight = Mathf.Max(radius + 0.01f, (cap.height * lossyY) * 0.5f);

            Vector3 p1 = worldCenter + Vector3.up * (halfHeight - 0.01f) + forward * 0.05f;
            Vector3 p2 = worldCenter - Vector3.up * (halfHeight - 0.01f) + forward * 0.05f;

            if (Physics.CapsuleCast(p1, p2, radius, forward, out hit, sensorRange, mask))
            {
                anyHit = true;
                nearestDist = hit.distance;
                Vector3 refl = Vector3.Cross(Vector3.up, hit.normal).normalized; // always lateral turn
                aggregateAvoid += refl;
            }
        }
        else
        {
            // Fallback ray probes
            Vector3 originBase = pos + forward * 0.05f + Vector3.up * 0.08f;
            Vector3[] dirs = new Vector3[]
            {
                forward,
                (forward + fish.right * 0.5f).normalized,
                (forward - fish.right * 0.5f).normalized,
            };

            for (int i = 0; i < dirs.Length; i++)
            {
                if (Physics.Raycast(originBase, dirs[i], out hit, sensorRange, mask))
                {
                    anyHit = true;
                    nearestDist = Mathf.Min(nearestDist, hit.distance);
                    Vector3 refl = Vector3.Cross(Vector3.up, hit.normal).normalized; // lateral turn
                    aggregateAvoid += refl;
                }
            }

            // SphereCast for corners
            if (Physics.SphereCast(originBase, sphereRadiusFallback, forward, out hit, sensorRange * 0.6f, mask))
            {
                anyHit = true;
                nearestDist = Mathf.Min(nearestDist, hit.distance);
                Vector3 away = (pos - hit.point);
                away.y = 0f;
                if (away.sqrMagnitude > 0.001f) aggregateAvoid += away.normalized;
            }
        }

        if (!anyHit)
            return false;

        // determine safe forward movement: stop slightly before obstacle
        maxMove = Mathf.Max(0f, nearestDist - safeMargin);

        aggregateAvoid.y = 0f;
        if (aggregateAvoid.sqrMagnitude < 0.001f)
            aggregateAvoid = Vector3.Cross(Vector3.up, hit.normal).normalized; // fallback

        steerDir = aggregateAvoid.normalized;
        return true;
    }
}
