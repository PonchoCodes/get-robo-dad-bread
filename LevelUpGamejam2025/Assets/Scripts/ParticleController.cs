using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ParticleController : MonoBehaviour
{
    [SerializeField] ParticleSystem particle;
    private ParticleSystem instantiatedParticle;
    public void InitializeParticle()
    {
        instantiatedParticle = Instantiate(particle, transform.position, quaternion.identity);
    }

    public void DestroyParticle(float timeBeforeDestruction)
    {
        Destroy(instantiatedParticle, timeBeforeDestruction);
    }

}
