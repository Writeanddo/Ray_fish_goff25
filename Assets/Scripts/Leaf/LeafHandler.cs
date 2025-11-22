using System.Collections.Generic;
using UnityEngine;

public class LeafHandler : MonoBehaviour
{
    public MeshRenderer meshRenderer;        // Assign in inspector
    public ParticleSystem particleEffect;    // Assign in inspector
    public BoxCollider boxCollider;
    public bool isAvailable = true;
    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        boxCollider = GetComponent<BoxCollider>();
    }
    public void DestroyLeaf()
    {
        if (!isAvailable)
            return;

        isAvailable = false;

        // disable mesh
        if (meshRenderer != null)
            meshRenderer.enabled = false;
        if(boxCollider != null)
        {
            boxCollider.enabled = false;
        }
        // play particle
        if (particleEffect != null)
            particleEffect.Play();
    }
    public void ReactToScatterWaveDynamic(List<(Vector3 position, float radius, float timer)> scatterPoints,
                                 BoxCollider zone)
    {

        Vector3 pos = transform.position;
        Vector3 fleeDir = Vector3.zero;

        // accumulate flee vector from all danger points
        foreach (var dp in scatterPoints)
        {
            Vector3 flatPos = new Vector3(pos.x, 0f, pos.z);
            Vector3 flatDanger = new Vector3(dp.position.x, 0f, dp.position.z);

            float dist = Vector3.Distance(flatPos, flatDanger);
            if (dist < dp.radius)
            {
                DestroyLeaf();
            }
        }

    }
}
