using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public bool canInteract = true;
    public string prompt = "";

    public UnityEvent onInteract;

    public static bool globalInteractionLocked = false;

    // Reference to the specific interactable component
    private IInteractable interactableComponent;

    void Start()
    {
        // Find the IInteractable component on this GameObject
        interactableComponent = GetComponent<IInteractable>();


    }

    public void TriggerInteraction()
    {
        if (canInteract && interactableComponent != null)
        {
            interactableComponent.Interact();
        }

        onInteract?.Invoke();
    }

    public string GetPrompt()
    {
        string text = "";
        if (globalInteractionLocked) return text;
        if (interactableComponent != null)
        {
            text = interactableComponent.GetInteractionPrompt();
        }
        else
        {
            text = prompt;
        }
            return text;
    }
}
