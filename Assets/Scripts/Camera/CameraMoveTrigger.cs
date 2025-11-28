using UnityEngine;

public class CameraMoveTrigger : MonoBehaviour
{
    [SerializeField] public SectionNumber sectionNumber = SectionNumber.One;
    [SerializeField] public LevelDesignViews levelDesignViews;
    [SerializeField] private float lerpDuration = 1.5f;


    private bool isMoving = false;

    private void OnTriggerEnter(Collider other)
    {

        if (!other.GetComponent<FlockManager>()) return;
        if (isMoving) return;

    
        StopAllCoroutines();
        StartCoroutine(MoveCamera());
    }

    public enum SectionNumber
    {
        One, Two, Three,Four
    }

    private System.Collections.IEnumerator MoveCamera()
    {
        isMoving = true;

  
        Vector3 endPos;
        Quaternion endRot;

  
        Vector3 startPos = Camera.main.transform.position;
        Quaternion startRot = Camera.main.transform.rotation;

     
        Transform targetTransform;

        switch (sectionNumber)
        {
            case SectionNumber.Two:
                targetTransform = levelDesignViews.cameraTransformSection2;
                break;
            case SectionNumber.Three:
                targetTransform = levelDesignViews.cameraTransformSection3;
                break;
            case SectionNumber.Four:
                targetTransform = levelDesignViews.cameraTransformSection4;
                break;
            case SectionNumber.One:
            default:
                targetTransform = levelDesignViews.cameraTransformSection1;
                break;
        }

     
        if (targetTransform == null)
        {
            Debug.LogError("Camera target transform is null! Check LevelDesignViews assignment.", this);
            isMoving = false;
            yield break; 
        }


        endPos = targetTransform.position;
        endRot = targetTransform.rotation;


        float t = 0f;

        // Smoothly move/rotate camera
        while (t < 1f)
        {
            t += Time.deltaTime / lerpDuration;

            // Lerp position and rotation
            Camera.main.transform.position = Vector3.Lerp(startPos, endPos, t);
     
            Camera.main.transform.rotation = Quaternion.Slerp(startRot, endRot, t);

            yield return null;
        }

      
        Camera.main.transform.position = endPos;
        Camera.main.transform.rotation = endRot;

        isMoving = false;
    }
}