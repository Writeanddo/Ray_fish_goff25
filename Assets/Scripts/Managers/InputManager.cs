using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    
    void Awake() => Instance = this;

    void Update()
    {
        if (Mouse.current == null) return;

        HandleDangerInput();
        HandleScatterInput();
    }

    void HandleDangerInput()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(screenPos);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("FlockCoordinator")))
            {
                EventManager.Instance?.TriggerDangerWave(hit.point, 3f, 1f, 0.1f);
            }
        }
    }

    void HandleScatterInput()
    {
        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(screenPos);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("FlockCoordinator")))
            {
                EventManager.Instance?.TriggerScatterWave(hit.point, 4f, 1f, 0.1f);
            }
        }
    }
}
