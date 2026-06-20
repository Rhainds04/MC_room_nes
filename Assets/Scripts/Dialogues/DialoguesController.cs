using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class DialogueChoice
{
    public string playerLine;
    public string npcLine;
}

[System.Serializable]
public class DialogueEntry
{
    public string dialogueKey;
    public string[] lines;
    public bool hasChoices;
    public DialogueChoice[] choices;
}

[System.Serializable]
public class SimpleDialogueData
{
    public string tempName;
    public string characterName;
    public string changeCharacterName;
    public DialogueEntry[] dialogues;
}

public class DialoguesController : MonoBehaviour
{
    [Header("Settings")]
    public string jsonFileName;
    public string startingDialogue = "firstMeeting";
    public string nextDialogue;
    public float typingSpeed = 0.04f;

    public Color textColor;
    public Color hoverColor;

    public SimpleDialogueData dialogueData;
    private string[] currentDialogue;
    private bool hasChoices;
    private bool activeChoiceMade = false;
    private DialogueChoice[] currentChoices;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool dialogueActive = false;
    private Coroutine typingCoroutine;
    private Interactable interactable;

    [Header("Sound settings")]
    [SerializeField] private AudioClip[] dialogueSounds;
    private AudioSource audioSource;
    [Range(1, 5)]
    [SerializeField] private float SoundFrequency = 2;
    [Range(-3, 3)]
    [SerializeField] private float minPitch = 0.5f;
    [Range(-3, 3)]
    [SerializeField] private float maxPitch = 3f;
    [SerializeField] private bool makePredictable;

    public event System.Action OnDialogueEnded;

    void Start()
    {
        LoadDialogues();
        DialogueUI.Instance.dialoguePanel.SetActive(false);
        nextDialogue = startingDialogue;
        interactable = GetComponent<Interactable>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (dialogueActive && Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                SkipTyping();
            }
            else
            {
                if (currentLineIndex >= currentDialogue.Length - 1)
                {
                    EndDialogue();
                }
                else
                {
                    NextLine();
                }
            }
        }
    }

    private void LoadDialogues()
    {
        string jsonPath = Application.streamingAssetsPath + "/Dialogues/" + jsonFileName + ".json";
        if (System.IO.File.Exists(jsonPath))
        {
            string jsonContent = System.IO.File.ReadAllText(jsonPath);
            dialogueData = JsonUtility.FromJson<SimpleDialogueData>(jsonContent);
        }
    }

    public void StartDialogue(string nextDialogue)
    {
        DialogueEntry dialogue = GetDialogue(nextDialogue);

        if (dialogue != null)
        {
            interactable.canInteract = false;
            currentDialogue = dialogue.lines;
            hasChoices = dialogue.hasChoices;
            currentChoices = dialogue.choices;
            currentLineIndex = 0;
            dialogueActive = true;
            activeChoiceMade = false;

            PlayerController.canPlayerWalk = false;
            PlayerController.canPlayerLook = false;
            PlayerController.Instance.crossair.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            DialogueUI.Instance.dialoguePanel.SetActive(true);
            DialogueUI.Instance.characterNameText.text = dialogueData.changeCharacterName == dialogue.dialogueKey ? dialogueData.characterName : dialogueData.tempName;

            DialogueUI.Instance.OnChoiceClicked = (choiceIndex) => OnChoiceClicked(choiceIndex);


            ShowCurrentLine();
        }
    }

    DialogueEntry GetDialogue(string key)
    {
        foreach (DialogueEntry dialogue in dialogueData.dialogues)
        {
            if (dialogue.dialogueKey == key)
                return dialogue;
        }
        return null;
    }

    private void ShowCurrentLine()
    {
        if (currentLineIndex < currentDialogue.Length)
        {
            string lineText = currentDialogue[currentLineIndex];
            typingCoroutine = StartCoroutine(TypeText(lineText));
        }
        else
        {
            EndDialogue();
        }
    }

    private void OnChoiceClicked(int choiceIndex)
    {
        if (!hasChoices || activeChoiceMade || isTyping) return;

        activeChoiceMade = true;

        // Show the NPC's response to the choice
        string npcResponse = currentChoices[choiceIndex].npcLine;
        StartCoroutine(ShowChoiceResponse(npcResponse));
    }

    private IEnumerator ShowChoiceResponse(string response)
    {
        // Hide choices
        DialogueUI.Instance.choice1Text.text = "";
        DialogueUI.Instance.choice2Text.text = "";

        // Type out NPC response
        yield return StartCoroutine(TypeText(response));

        // Wait a moment then end dialogue
        yield return new WaitForSeconds(1f);
        EndDialogue();
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;

        DialogueUI.Instance.dialogueText.text = "";
        DialogueUI.Instance.choice1Text.text = "";
        DialogueUI.Instance.choice2Text.text = "";

        DialogueUI.Instance.dialogueText.color = textColor;
        DialogueUI.Instance.characterNameText.color = textColor;
        DialogueUI.Instance.choice1Text.color = textColor;
        DialogueUI.Instance.choice2Text.color = textColor;

        foreach (char letter in text.ToCharArray())
        {
            PlayDialogueSound(letter, letter);
            DialogueUI.Instance.dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
            audioSource.Stop();
        }

        if(currentLineIndex == currentDialogue.Length - 1 && hasChoices && !activeChoiceMade)
        {
            for (int i = 0; i < currentChoices.Length; i++)
            {
                TextMeshProUGUI currentChoiceField = i == 0 ? DialogueUI.Instance.choice1Text : DialogueUI.Instance.choice2Text;
                typingCoroutine = StartCoroutine(TypeChoices(currentChoices[i].playerLine, currentChoiceField));
            }
        }
        isTyping = false;
    }

    private IEnumerator TypeChoices(string choices, TextMeshProUGUI choiceText)
    {
        choiceText.text = "";

        foreach (char letter in choices)
        {
            choiceText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    private void SkipTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        DialogueUI.Instance.dialogueText.text = currentDialogue[currentLineIndex];
        if (hasChoices)
        {
            DialogueUI.Instance.choice1Text.text = currentChoices[0].playerLine;
            DialogueUI.Instance.choice2Text.text = currentChoices[1].playerLine;
        }

        isTyping = false;
    }

    public void NextLine()
    {
        currentLineIndex++;
        ShowCurrentLine();
    }

    private void EndDialogue()
    {
        if (hasChoices && !activeChoiceMade) return;

        dialogueActive = false;
        isTyping = false;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        PlayerController.canPlayerWalk = true;
        PlayerController.canPlayerLook = true;
        PlayerController.Instance.crossair.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        DialogueUI.Instance.dialoguePanel.SetActive(false);

        DialogueUI.Instance.OnChoiceClicked = null;

        interactable.canInteract = true;

        OnDialogueEnded?.Invoke();

    }

    private void PlayDialogueSound(int currentDisplayedCharacterCount, char currentDisplayedCharacter)
    {
        if (currentDisplayedCharacterCount % SoundFrequency == 0)
        {
            AudioClip soundClip = null;
            if (makePredictable)
            {
                int hashCode = currentDisplayedCharacter.GetHashCode();
                //sound clip
                int predictableIndex = hashCode % dialogueSounds.Length;
                soundClip = dialogueSounds[predictableIndex];
                //pitch
                int minPitchInt = (int)(minPitch * 100);
                int maxPitchInt = (int)(maxPitch * 100);
                int pitchRangeInt = maxPitchInt - minPitchInt;
                //if there is no range then skip selection
                if (pitchRangeInt != 0)
                {
                    int predictablePitchInt = (hashCode % pitchRangeInt) + minPitchInt;
                    float predictablePitch = predictablePitchInt / 100f;
                }
                else
                {
                    audioSource.pitch = minPitch;
                }
            }
            else
            {
                int randomIndex = Random.Range(0, dialogueSounds.Length);
                soundClip = dialogueSounds[randomIndex];
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            audioSource.PlayOneShot(soundClip);
        }
    }
}