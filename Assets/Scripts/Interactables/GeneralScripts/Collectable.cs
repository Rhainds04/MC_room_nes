using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour, IInteractable
{
    public string itemName;
    [SerializeField] private AudioClip audioClip;
    private AudioSource audioSource;
    public Sprite itemIcon;

    private void Start()
    {
        if (audioClip != null)
        {
            audioSource = GameObject.Find("Player").GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        // Register when enabled (works across scene loads)
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.RegisterCollectable(this);
        }
    }

    private void OnDisable()
    {
        // Unregister when disabled
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.UnregisterCollectable(this);
        }
    }

    private void OnDestroy()
    {
        // Unregister when destroyed
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.UnregisterCollectable(this);
        }
    }

    public void Interact()
    {
        ExecuteSound();
        ManageInventory();
    }

    public string GetInteractionPrompt()
    {
        return itemName + " (E)";
    }

    private void ExecuteSound()
    {
        if (audioClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(audioClip);
        }
        gameObject.SetActive(false);
    }

    private void ManageInventory()
    {
        switch (itemName)
        {
            case "Terminal Installer":
                InventoryManager.Instance.hasTerminalInstaller = true;
                Debug.Log("got a usb man");
                break;
            case "HandGun":
                InventoryManager.Instance.hasHandgun = true;
                Debug.Log("new toy to play with");
                break;
            case "Conference Key":
                InventoryManager.Instance.hasConferenceRoomKey = true;
                Debug.Log("new room in sight");
                break;
            case "Sales Key":
                InventoryManager.Instance.hasSalesRoomKey = true;
                Debug.Log("new room in sight");
                break;
            case "Accounting Key":
                InventoryManager.Instance.hasAccountingRoomKey = true;
                Debug.Log("new room in sight");
                break;
            case "Pete's Office Key":
                InventoryManager.Instance.hasMarcusOfficeKey = true;
                Debug.Log("new room in sight");
                break;
            case "Office Key":
                InventoryManager.Instance.hasOfficeRoomKey = true;
                Debug.Log("new room in sight");
                break;
            case "Hammer":
                InventoryManager.Instance.hasHammer = true;
                Debug.Log("Hammer?? for what?");
                break;
            case "Red marker":
                InventoryManager.Instance.hasMarker = true;
                Debug.Log("A marker?");
                break;
            default:
                Debug.Log("invalid");
                break;
        }

        InventoryManager.Instance.AddItemToInventory(this);
    }
}