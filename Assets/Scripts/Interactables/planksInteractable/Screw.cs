using UnityEngine;

public class Screw : MonoBehaviour, IInteractable
{
    public bool isUnscrewed = false;
    public WoodPlank parentPlank; // assigné dans l’inspector

    public string GetInteractionPrompt()
    {
        return isUnscrewed || !InventoryManager.Instance.hasHammer ? "" : "Unscrew (E)";
    }

    public void Interact()
    {
        if (!isUnscrewed && InventoryManager.Instance.hasHammer)
        {
            isUnscrewed = true;
            gameObject.SetActive(false);
            parentPlank.OnScrewRemoved();
        }
    }
}
