using UnityEngine;

public class Torch : MonoBehaviour
{
    [Header("Torch Settings")]
    public Light pointLight;                   // Assigned point light
    public ParticleSystem fireParticles;       // Particle system for fire
    public float onIntensity = 5f;             // Light intensity when ON
    public float offIntensity = 0f;            // Light intensity when OFF
    public float fadeSpeed = 5f;               // How fast light fades

    private bool isOn = false;
    //private ParticleSystem.EmissionModule emission;

    void Start()
    {
        if (fireParticles != null)

        ApplyStateInstant();
    }

    void Update()
    {
        if (pointLight == null) return;

        float target = isOn ? onIntensity : offIntensity;
        pointLight.intensity = Mathf.Lerp(pointLight.intensity, target, Time.deltaTime * fadeSpeed);
    }


    public void TurnOn()
    {
        isOn = true;
        UpdateParticles(true);
    }

    public void TurnOff()
    {
        isOn = false;
        UpdateParticles(false);
    }

    // ----------------------

    void UpdateParticles(bool state)
    {
        if (fireParticles == null) return;



        if (state && !fireParticles.isPlaying)
            fireParticles.Play();
        else if (!state && fireParticles.isPlaying)
            fireParticles.Stop();
    }

    void ApplyStateInstant()
    {
        if (pointLight != null)
            pointLight.intensity = isOn ? onIntensity : offIntensity;

        UpdateParticles(isOn);
    }
}
