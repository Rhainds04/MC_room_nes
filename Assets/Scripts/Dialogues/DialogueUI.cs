using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI choice1Text;
    public TextMeshProUGUI choice2Text;
    public GameObject choice1Button;
    public GameObject choice2Button;

    public System.Action<int> OnChoiceClicked;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Setup buttons ONCE
        choice1Text.raycastTarget = true;
        choice2Text.raycastTarget = true;

        SetupChoiceButton(choice1Button, 0);
        SetupChoiceButton(choice2Button, 1);
    }

    void SetupChoiceButton(GameObject buttonObj, int choiceIndex)
    {
        EventTrigger trigger = buttonObj.GetComponent<EventTrigger>();

        if (trigger == null)
        {
            trigger = buttonObj.AddComponent<EventTrigger>();
        }
        else
        {
            trigger.triggers.Clear();
        }

        // Hover Enter
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => { OnChoiceHoverEnter(choiceIndex); });
        trigger.triggers.Add(entryEnter);

        // Hover Exit
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => { OnChoiceHoverExit(choiceIndex); });
        trigger.triggers.Add(entryExit);

        // Click
        EventTrigger.Entry entryClick = new EventTrigger.Entry();
        entryClick.eventID = EventTriggerType.PointerClick;
        entryClick.callback.AddListener((data) => { OnChoiceClicked?.Invoke(choiceIndex); });
        trigger.triggers.Add(entryClick);
    }

    void OnChoiceHoverEnter(int choiceIndex)
    {
        TextMeshProUGUI choiceText = choiceIndex == 0 ? choice1Text : choice2Text;
        choiceText.color = Color.yellow; // ou ta couleur hover
    }

    void OnChoiceHoverExit(int choiceIndex)
    {
        TextMeshProUGUI choiceText = choiceIndex == 0 ? choice1Text : choice2Text;
        choiceText.color = Color.white; // ou ta couleur normale
    }
}