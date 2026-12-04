using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;

    void Start()
    {
        SetDialogueVolume(-30);
        SetSFXVolume(-30);    
        SetMusicVolume(-30);    
    }
  public void SetDialogueVolume(float level)
    {
        audioMixer.SetFloat("ExposedDialogue", level);
    }

    public void SetSFXVolume(float level)
    {
        audioMixer.SetFloat("ExposedSoundFX", level);
    }
    
    public void SetMusicVolume(float level)
    {
        audioMixer.SetFloat("ExposedMusic", level);
    }
}
