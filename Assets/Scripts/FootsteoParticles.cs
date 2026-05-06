using UnityEngine;

public class FootstepParticles : MonoBehaviour
{
    public ParticleSystem dustParticles;
    public float footSpacing = 0.01f; 
    private bool isLeftFoot = true;  
    public void PlayFootstep()
    {
        float side = isLeftFoot ? -footSpacing : footSpacing;
        Vector3 spawnPos = transform.position + (transform.right * side) + (transform.up * 0.1f);

        dustParticles.transform.position = spawnPos;

        dustParticles.Play();

        isLeftFoot = !isLeftFoot;
    }
}
