using UnityEngine;


    public class RippleSpawner : MonoBehaviour
    {
        public static RippleSpawner Instance;
        [SerializeField] private GameObject Ripple;
        [SerializeField] private Camera RippleCamera;
        
        
        void Awake() => Instance = this;
        void Start()
        {
            
            if (EventManager.Instance != null)
            {
                EventManager.Instance.OnDangerWaveTriggered += SpawnRippleAtLocation;
               // EventManager.Instance.OnScatterWaveTriggered += GetScatterPointFromInputEventAndAddToList;
            }
        }

        void SpawnRippleAtLocation(Vector3 pos, float radius, float strength, float duration)
        {
            GameObject RippleInstance = Instantiate(Ripple, pos, Quaternion.identity);
            RippleInstance.GetComponent<ParticleSystem>().Play(true);
            RippleCamera.GetComponent<SetInteractiveShaderEffects>().target = RippleInstance.transform;
            
            
        }
    }
