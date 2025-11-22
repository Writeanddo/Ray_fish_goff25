using System.Collections.Generic;
using UnityEngine;

public class FlockAreaManager : MonoBehaviour
{
    public static FlockAreaManager Instance;

    [Header("Area")]
    public BoxCollider zone;

    [HideInInspector] public List<FlockAgent> flocks = new();
    public List<LeafHandler> leafs = new();

    [HideInInspector] public List<(Vector3 position, float radius, float timer)> dangerPoints = new();
    public List<(Vector3 position, float radius, float timer)> scatterPoints = new();

    void Awake() => Instance = this;

    void Start()
    {
        flocks.AddRange(FindObjectsByType<FlockAgent>(sortMode: FindObjectsSortMode.InstanceID));
        leafs.AddRange(FindObjectsByType<LeafHandler>(sortMode: FindObjectsSortMode.InstanceID));

        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnDangerWaveTriggered += GetDangerPointFromInputEventAndAddToList;
            EventManager.Instance.OnScatterWaveTriggered += GetScatterPointFromInputEventAndAddToList;
        }
    }

    void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnDangerWaveTriggered -= GetDangerPointFromInputEventAndAddToList;
            EventManager.Instance.OnScatterWaveTriggered -= GetScatterPointFromInputEventAndAddToList;
        }
    }

    void Update()
    {
        UpdateWaveTimers(dangerPoints);
        UpdateWaveTimers(scatterPoints);

        UpdateFlockReactionsToDangerWave();
        UpdateFlockReactionsToScatterWave();
    }

    void UpdateWaveTimers(List<(Vector3 position, float radius, float timer)> waves)
    {
        for (int i = waves.Count - 1; i >= 0; i--)
        {
            var w = waves[i];
            w.timer -= Time.deltaTime;

            if (w.timer <= 0) waves.RemoveAt(i);
            else waves[i] = w;
        }
    }

    void UpdateFlockReactionsToDangerWave()
    {
        foreach (var flock in flocks)
            flock.ReactToDangerWaveDynamic(dangerPoints, zone);
    }

    void UpdateFlockReactionsToScatterWave()
    {
        foreach (var flock in flocks)
            flock.ReactToScatterWaveDynamic(scatterPoints, zone);

        foreach (var leaf in leafs)
            leaf.ReactToScatterWaveDynamic(scatterPoints, zone);
    }

    public void AddDangerPointToDangerPointsList(Vector3 pos, float radius, float duration)
    {
        if (zone.bounds.Contains(pos)) dangerPoints.Add((pos, radius, duration));
        AudioController.Instance?.PlaySFX("Splash");
    }

    public void AddScatterPointToScatterPointsList(Vector3 pos, float radius, float duration)
    {
        if (zone.bounds.Contains(pos)) scatterPoints.Add((pos, radius, duration));
        AudioController.Instance?.PlaySFX("Splash");
    }

    void GetDangerPointFromInputEventAndAddToList(Vector3 pos, float radius, float strength, float duration)
        => AddDangerPointToDangerPointsList(pos, radius, duration);

    void GetScatterPointFromInputEventAndAddToList(Vector3 pos, float radius, float strength, float duration)
        => AddScatterPointToScatterPointsList(pos, radius, duration);

    void OnDrawGizmosSelected()
    {
        if (dangerPoints == null) return;

        foreach (var dp in dangerPoints)
        {
            Gizmos.color = Color.Lerp(Color.red, Color.clear, dp.timer / 2f);
            Gizmos.DrawWireSphere(dp.position, dp.radius);
        }
    }
}
