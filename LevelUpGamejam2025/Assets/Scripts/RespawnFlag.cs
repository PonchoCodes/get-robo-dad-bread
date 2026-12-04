using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnFlag : MonoBehaviour
{
    SpriteRenderer SR;
    [SerializeField] Color unlockedColor;
    [Header("Audio")]
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip SFXRespawnFlag;
    AudioManager audioManager;
    bool firstTime = true;

    void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    public void changeColor(Color clr)
    {
        SR.color = clr;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && firstTime)
        {
            changeColor(unlockedColor);
            audioManager.createSFXWithVariedPitch(SFXRespawnFlag, Camera.main.transform, 1f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
            firstTime = false;
        }    
    }
}
 