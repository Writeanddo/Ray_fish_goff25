using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public static FlockManager instance;

    [Header("Fish Spawn Settings")]
    public GameObject normalFishPrefab;
    public GameObject pufferFishPrefab;
    public GameObject lightFishPrefab;

    public int pufferChildFishesToSpawnCount = 1;
    public int lightChildFishesToSpwanCount = 0;
    public int normalChildFishesToSpwanCount = 3;
    public int currentChildFishCount = 0;
    public Vector3 flockBounds = new Vector3(0.2f, 0.2f, 0.2f);

    public System.Collections.Generic.List<GameObject> allFishes;
    public Vector3 internalFlockTarget;
    private HashSet<GameObject> removalQueue = new HashSet<GameObject>();


    [Header("Flock Members Behaviour Settings")]
    [Range(0f, 10f)] public float minSpeed = 2.94f;
    [Range(0f, 10f)] public float maxSpeed = 3.2f;
    [Range(0f, 30f)] public float neighbourDist = 0.7f;
    [Range(0f, 3f)] public float rotationSpeed = 1.5f;


    void Awake()
    {
        MakeInstance();
        SpawnChildFishes();
    }


    void Update()
    {
        UpdateGoalPosition();
    }
    void LateUpdate()
    {
        if (removalQueue.Count == 0) return;

        foreach (var fish in removalQueue)
        {
            allFishes.Remove(fish);
        }

        removalQueue.Clear();
        currentChildFishCount = allFishes.Count;
    }
    void MakeInstance()
    {
        if (instance == null)
            instance = this;
    }

    /// <summary>
    /// Spawns the fish objects within the defined bounds around the coordinator.
    /// </summary>
    void SpawnChildFishes()
    {
        allFishes = new List<GameObject>();

        int totalToSpawn = normalChildFishesToSpwanCount + pufferChildFishesToSpawnCount + lightChildFishesToSpwanCount;
        int spawnedNormal = 0;
        int spawnedPuffer = 0;
        int spawnedLight = 0;

        for (int i = 0; i < totalToSpawn; i++)
        {
            GameObject prefabToSpawn;

            // Decide which type to spawn based on remaining quota
            if (spawnedPuffer < pufferChildFishesToSpawnCount)
            {
                prefabToSpawn = pufferFishPrefab;  
                spawnedPuffer++;
            }
            else if (spawnedNormal < normalChildFishesToSpwanCount)
            {
                prefabToSpawn = normalFishPrefab; 
                spawnedNormal++;
            }
            else if (spawnedLight < lightChildFishesToSpwanCount)
            {
                prefabToSpawn = lightFishPrefab;
                spawnedLight++;
            }
            else
            {
    
                prefabToSpawn = normalFishPrefab;
            }

            Vector3 randomOffset = new Vector3(
                Random.Range(-flockBounds.x, flockBounds.x),
                Random.Range(-flockBounds.y, flockBounds.y),
                Random.Range(-flockBounds.z, flockBounds.z)
            );

            Vector3 spawnPos = transform.position + randomOffset;
            GameObject fish = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

            allFishes.Add(fish);
            currentChildFishCount++;
        }
    }


    [ContextMenu("Force All Children to Stray")]
    public void ForceAllFishToStray()
    {
        if (allFishes == null )
        {
            Debug.LogWarning("The list of fish (allFishes) is empty or not initialized.");
            return;
        }

        foreach (GameObject fish in allFishes)
        {
            if (fish == null) continue;

            // Get the FishBehavior component from the GameObject
            ChildFishBehaviorSystem childFishBehaviorSystem = fish.GetComponent<ChildFishBehaviorSystem>();

            if (childFishBehaviorSystem != null)
            {
                // Call the public Stray() method on the individual fish
                childFishBehaviorSystem.Stray();
            }
            else
            {
                Debug.LogError($"Fish '{fish.name}' does not have a ChildFishBehavior component attached.");
            }
        }
    }
    public void ForceAllFishSoftStray()
    {
        foreach (var fish in allFishes)
        {
            if (fish == null) continue;

            var child = fish.GetComponent<ChildFishBehaviorSystem>();
            if (child != null)
            {
                child.SoftStray();                 // Trigger stray immediately
            }
        }
    }
    
    /// <summary>
    /// Occasionally changes the internal goal position of the flock
    /// to create natural wandering movement.
    /// </summary>
    void UpdateGoalPosition()
    {
        if (Random.Range(0, 100) < 10)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-flockBounds.x, flockBounds.x),
                Random.Range(-flockBounds.y, flockBounds.y),
                Random.Range(-flockBounds.z, flockBounds.z)
            );

            internalFlockTarget = transform.position + randomOffset;
        }
    }

    /// <summary>
    /// Draws a gizmo indicating neighbour detection radius.
    /// </summary>
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, neighbourDist);
    }

    public void RemoveFishFromFishListIfExists(GameObject fish)
    {
        removalQueue.Add(fish);
    }

    public void AddFishToFishListIfMissing(GameObject fish)
    {
        // Check manually to avoid duplicates
        if (!allFishes.Contains(fish))
        {
            allFishes.Add(fish);
            currentChildFishCount = allFishes.Count;
        }
    }

}
