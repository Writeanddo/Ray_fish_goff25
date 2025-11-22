using UnityEngine;
using System;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;
    public Action<Vector3, float, float, float> OnDangerWaveTriggered;
    public Action<Vector3, float, float, float> OnScatterWaveTriggered;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    public void TriggerDangerWave(Vector3 position, float radius, float strength, float duration)
    {
        OnDangerWaveTriggered?.Invoke(position, radius, strength, duration);
    }
        public void TriggerScatterWave(Vector3 position, float radius, float strength, float duration)
    {
        OnScatterWaveTriggered?.Invoke(position, radius, strength, duration);
    }


}
