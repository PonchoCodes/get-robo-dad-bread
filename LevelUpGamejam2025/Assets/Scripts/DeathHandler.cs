using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    [SerializeField] GameObject currentRespawnPoint;
    [SerializeField] float yBuffer;

    [Header("Audio")]
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip SFXDeath;
    AudioManager audioManager;
    private void Awake()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.transform.tag == "RespawnPoint")
        {
            currentRespawnPoint = other.gameObject;
        }
    }

    public void OnDeath()
    {
        transform.position = currentRespawnPoint.transform.position;
        transform.position = new Vector3(transform.position.x, transform.position.y + yBuffer, transform.position.z);
        audioManager.createSFXWithVariedPitch(SFXDeath, Camera.main.transform, 1f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
                
    }
     
 
}
