using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    AudioSource audioSource;
    [SerializeField] AudioClip[] musicList;

    void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(musicLoop());
    }

    IEnumerator musicLoop()
    {
        foreach (AudioClip music in musicList)
        {
            audioSource.clip = music;
            audioSource.Play();
            yield return new WaitForSeconds(audioSource.clip.length);
        }
        StartAgain();
    }

    void StartAgain()
    {
        StartCoroutine(musicLoop());
    }
    
}
