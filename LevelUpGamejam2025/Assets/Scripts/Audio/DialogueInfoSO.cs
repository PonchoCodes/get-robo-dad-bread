using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueAudioInfo", menuName = "ScriptableObjects/DialogueAudioInfoSO", order = 1)]
public class DialogueInfoSO : ScriptableObject
{
    [SerializeField] string stringID;
    [SerializeField] float minPitch = 0.5f;
    [SerializeField] float maxPitch = 1.5f;
    [SerializeField] int soundFrequency = 1;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // Getters
    public string GetAudioStringID() { return stringID; }
    public float GetMinPitch() { return minPitch; }
    public float GetMaxPitch() { return maxPitch; }
    public int GetSoundFrequency() { return soundFrequency;}
}
