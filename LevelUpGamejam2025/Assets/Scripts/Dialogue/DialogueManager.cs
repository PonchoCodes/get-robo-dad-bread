using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Ink.Runtime;
using System;
using Unity.VisualScripting;
using UnityEngine.Timeline;
using UnityEngine.Playables;

public class DialogueManager : MonoBehaviour
{
    private static DialogueManager instance;
    public bool dialogueIsPlaying { get; private set; }
    private Story currentStory;
    private Coroutine displayLineCoroutine;

    [Header("Dialogue UI")]
    [SerializeField] GameObject dialoguePanel;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] TextMeshProUGUI displayNameText;
    [SerializeField] Animator portraitAnim;
    private Animator layoutAnimator;

    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;

    [Header("Sound")]
    [SerializeField] AudioClip[] soundClipDialogues;
    [SerializeField] DialogueInfoSO deafultAudioInfo;
    private DialogueInfoSO currentAudioInfo;

    AudioSource audioSource;

    [Header("Dialogue Settings")]
    [SerializeField] float timeBetweenLettersInDialogue = 0.03f;
    [SerializeField] bool stopAudioSource;

    [Header("NPC SOs")]
    [SerializeField] DialogueInfoSO[] audioInfos;
    Dictionary<string, DialogueInfoSO> audioInfoDictionary;

    // End game
    [SerializeField] PlayableDirector playableDirector;


    //Dialogue tags
    private const string SPEAKER_TAG = "speaker";
    private const string PORTRAIT_TAG = "portrait";
    private const string LAYOUT_TAG = "layout";
    private const string AUDIO_TAG = "audio";
    private const string CODE_TAG = "code";
    bool isAddingRichTextTag = false;

    ///-------------------------------------------- DIALOGUE CODE ------------------------------------------------------

    // Start is called before the first frame update
    void Awake()
    {
        if (instance != null)
        {
            Debug.Log("Second Instance of DM created, self destroying...");
            Destroy(instance);
        }
        layoutAnimator = dialoguePanel.GetComponent<Animator>();
        audioSource = gameObject.GetComponent<AudioSource>();
        currentAudioInfo = deafultAudioInfo;
        instance = this;
    }

    void Start()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        // Sets the list of choices text to be equal to that of our amount of choice gameobjects (dialogue options)
        choicesText = new TextMeshProUGUI[choices.Length];
        int choiceIndex = 0;

        foreach (GameObject choice in choices)
        {
            choicesText[choiceIndex] = choice.GetComponentInChildren<TextMeshProUGUI>();
            choiceIndex++;
        }
        InitializeAudioSODictionary();
    }

    void InitializeAudioSODictionary()
    {
        audioInfoDictionary = new Dictionary<string, DialogueInfoSO>();
        audioInfoDictionary.Add(deafultAudioInfo.GetAudioStringID(), deafultAudioInfo);
        foreach (DialogueInfoSO audioInfo in audioInfos)
        {
            audioInfoDictionary.Add(audioInfo.GetAudioStringID(), audioInfo);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EnterDialogueMode(TextAsset inkJson)
    {
        // Reset tags
        displayNameText.text = "???";
        portraitAnim.Play("Default");
        layoutAnimator.Play("right");
        currentStory = new Story(inkJson.text);
        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        if (currentStory.canContinue)
        {
            ManageDialog();
        }
        else
        {
            ExitDialogueMode();
        }
    }

    void ExitDialogueMode()
    {
        audioSource.Stop();
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = null;
        
        SetCurrentAudioInfo(deafultAudioInfo.GetAudioStringID());
    }

    public void ContinueStory()
    {
        if (dialogueIsPlaying)
        {
            ManageDialog();
        }
    }

    void ManageDialog()
    {
        // Continues the text or exits out if there is nothing else to be said
        if (currentStory.canContinue)
        {
            if (displayLineCoroutine != null)
            {
                StopCoroutine(displayLineCoroutine);
            }
            string nextLine = currentStory.Continue();
            // Handle tags
            HandleTags(currentStory.currentTags);
            // Displays the line of text
            displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));

            //Display choices if there are any for this dialogue
            DisplayChoices();

        }

        else
        {
            ExitDialogueMode();
        }
    }

    private IEnumerator DisplayLine(string lineOfText)
    {
        // Empty dialogue
        dialogueText.text = null;
        int visibleCharCount = 0;


        foreach (char letter in lineOfText.ToCharArray())
        {
            // Check for a rich text tag
            if (letter == '<' || isAddingRichTextTag)
            {
                isAddingRichTextTag = true;
                dialogueText.text += letter;
                if (letter == '>') { isAddingRichTextTag = false; }
            }
            else
            {
                PlayDialogueSound(visibleCharCount);
                visibleCharCount++;
                dialogueText.text += letter;
                yield return new WaitForSeconds(timeBetweenLettersInDialogue);
            }
        }
    }

    void PlayDialogueSound(int currentDisplayedCharactherCount)
    {

        float minPitch = currentAudioInfo.GetMinPitch();
        float maxPitch = currentAudioInfo.GetMaxPitch();
        int soundFrequency = currentAudioInfo.GetSoundFrequency();
        if (currentDisplayedCharactherCount % soundFrequency == 0)
        {
            if (stopAudioSource)
            {
                audioSource.Stop();
            }
            int randomSoundClipIndex = UnityEngine.Random.Range(0, soundClipDialogues.Length);
            AudioClip soundClip = soundClipDialogues[randomSoundClipIndex];
            audioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(soundClip);
        }
    }

    void HandleTags(List<string> currentTags)
    {
        foreach (string tag in currentTags)
        {
            string[] splitag = tag.Split(":");
            if (splitag.Length > 2)
            {
                Debug.LogError("Tag most likely written incorrectly, more than two values for the tag: " + tag);
            }
            string tagKey = splitag[0].Trim(); // PS. Trim cleans up any white space 
            string tagValue = splitag[1].Trim();

            // handle the tag
            switch (tagKey)
            {
                case SPEAKER_TAG:
                    displayNameText.text = tagValue;
                    break;
                case PORTRAIT_TAG:
                    portraitAnim.Play(tagValue);
                    break;
                case LAYOUT_TAG:
                    layoutAnimator.Play(tagValue);
                    break;
                case AUDIO_TAG:
                    SetCurrentAudioInfo(tagValue);
                    break;
                case CODE_TAG:
                    Invoke(tagValue, 5f);
                    break;
                default:
                    Debug.LogWarning("Tag came in but is not being handled: " + tag);
                    break;

            }
        }
    }

    void DisplayChoices()
    {

        List<Choice> currentChoices = currentStory.currentChoices;

        //Is our UI big enough to suppor the amount of choices
        if (currentChoices.Count > choices.Length)
        {
            Debug.Log("Too many choices, not enough UI to display them all ;(");
        }

        int currentChoicesIndex = 0;
        foreach (Choice choice in currentChoices)
        {
            //Set the amount of UI options we need to active
            choices[currentChoicesIndex].gameObject.SetActive(true);
            choicesText[currentChoicesIndex].text = choice.text;
            currentChoicesIndex++;
        }
        // Go trhough last remaining choices in UI and ensure they are hidden if they aren't needed
        for (int i = currentChoicesIndex; i < choices.Length; i++)
        {
            choices[i].SetActive(false);
        }

    }

    public void MakeChoice(int choiceIndex)
    {
        currentStory.ChooseChoiceIndex(choiceIndex);
        ContinueStory();
    }

    void SetCurrentAudioInfo(string id)
    {
        DialogueInfoSO audioInfo = null;
        audioInfoDictionary.TryGetValue(id, out audioInfo);
        if (audioInfo != null)
        {
            currentAudioInfo = audioInfo;
        }
        else
        {
            Debug.Log("No audio info matches ID:" + id);
        }
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    void end_game()
    {
        ExitDialogueMode();
        playableDirector.Play();
    }
    
}
