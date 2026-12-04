using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] AudioSource sfxObject;


    void Awake()
    {
        if (instance != null)
        {
            Debug.Log("Second Instance of AudioManager created, self destroying...");
            Destroy(this);
        }
        instance = this;
    }

    public void createSFX(AudioClip sfx, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(sfxObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = audioSource.clip.length;

        Destroy(audioSource, clipLength);
    }

    public void createSFXDestroyAfterXSeconds(AudioClip sfx, Transform spawnTransform, float volume, float secondsBeforeDestruction)
    {
        AudioSource audioSource = Instantiate(sfxObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.Play();

        Destroy(audioSource.gameObject, secondsBeforeDestruction);
    }

    public void createSFXWithVariedPitch(AudioClip sfx, Transform spawnTransform, float volume, float pitch)
    {
        AudioSource audioSource = Instantiate(sfxObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.Play();
        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void createSFXWithVariedPitchDestroysAfterXSeconds(AudioClip sfx, Transform spawnTransform, float volume, float pitch, float secondsBeforeDestruction)
    {
        AudioSource audioSource = Instantiate(sfxObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.Play();

        Destroy(audioSource.gameObject, secondsBeforeDestruction);
    }
}
