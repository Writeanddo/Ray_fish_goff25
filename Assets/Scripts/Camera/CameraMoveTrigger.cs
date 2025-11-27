using UnityEngine;

public class CameraMoveTrigger : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform targetPosition;
    [SerializeField] private float lerpDuration = 1.5f;

    private bool isMoving = false;

    private void OnTriggerEnter(Collider other)
    {
        // Only react to FlockManager
        if (!other.GetComponent<FlockManager>()) return;
        if (isMoving) return;

        StartCoroutine(MoveCamera());
    }

    private System.Collections.IEnumerator MoveCamera()
    {
        isMoving = true;

        // Start and end points
        Vector3 startPos = cameraTransform.position;
        Quaternion startRot = cameraTransform.rotation;

        Vector3 endPos = targetPosition.position;
        Quaternion endRot = targetPosition.rotation;

        float t = 0f;

        // Smoothly move/rotate camera
        while (t < 1f)
        {
            t += Time.deltaTime / lerpDuration;

            // Lerp position and rotation
            cameraTransform.position = Vector3.Lerp(startPos, endPos, t);
            cameraTransform.rotation = Quaternion.Lerp(startRot, endRot, t);

            yield return null;
        }

        isMoving = false;
    }
}
