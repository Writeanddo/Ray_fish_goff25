using UnityEngine;


    public class RippleSpawner : MonoBehaviour
    {
        public static RippleSpawner Instance;
        [SerializeField] private GameObject Ripple;
    [SerializeField] private GameObject BigRipple;
    [SerializeField] private Camera RippleCamera;
        
        
        void Awake() => Instance = this;
        void Start()
        {
            
            if (EventManager.Instance != null)
            {
                EventManager.Instance.OnDangerWaveTriggered += SpawnRippleAtLocation;
                EventManager.Instance.OnScatterWaveTriggered += SpawnBigRippleAtLocation;
            }
        }

        void SpawnRippleAtLocation(Vector3 pos, float radius, float strength, float duration)
        {
            GameObject RippleInstance = Instantiate(Ripple, pos, Quaternion.identity);
            RippleInstance.GetComponent<ParticleSystem>().Play(true);
            RippleCamera.GetComponent<SetInteractiveShaderEffects>().target = RippleInstance.transform;
            
            
        }

    void SpawnBigRippleAtLocation(Vector3 pos, float radius, float strength, float duration)
    {
        GameObject RippleInstance = Instantiate(BigRipple, pos, Quaternion.identity);
        RippleInstance.GetComponent<ParticleSystem>().Play(true);
        RippleCamera.GetComponent<SetInteractiveShaderEffects>().target = RippleInstance.transform;


    }
}
