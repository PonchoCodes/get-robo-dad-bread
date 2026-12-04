using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Battery : MonoBehaviour
{
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip battery;
    AudioManager audioManager;
    ParticleController[] particleControllers;

    void Awake()
    {
        particleControllers = gameObject.GetComponentsInChildren<ParticleController>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            audioManager.createSFXWithVariedPitch(battery, Camera.main.transform, 1f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
            Destroy(gameObject);
        }
         // Create particles
            foreach (ParticleController particleScript in particleControllers)
            {
                particleScript.InitializeParticle();
            }
  }
}
