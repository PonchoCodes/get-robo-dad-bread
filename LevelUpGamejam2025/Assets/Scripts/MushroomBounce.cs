using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MushroomBounce : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] float baseBounciness = 20f;
    Animator anim;

     [Header("Audio")]
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip SFXBounceJump;
    AudioManager audioManager;


    void Awake()
    {
        GameObject Player = GameObject.FindWithTag("Player");
        playerMovement = Player.GetComponent<PlayerMovement>();
        anim = gameObject.GetComponent<Animator>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.tag == "Player")
        {
            if (playerMovement != null)
            {
                playerMovement.launchPlayer(1, 1, 1, baseBounciness, 0, 0);
                anim.SetTrigger("bounce");
                playerMovement.SetCanDash(true);
                audioManager.createSFXWithVariedPitch(SFXBounceJump, Camera.main.transform, 1f, UnityEngine.Random.Range(1.3f - pitchVariance, 1.3f + pitchVariance));
            }
            
        }
    }
}
