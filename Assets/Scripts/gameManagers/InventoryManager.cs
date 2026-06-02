using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory Settings")]
    [SerializeField] private int inventorySize = 3;

    [Header("UI References")]
    [SerializeField] private GameObject[] inventorySlots;

    // Current inventory state
    private Collectable[] currentInventoryItems;
    public Collectable currentSelectedItem = null;
    public string currentSelectedItemName = "";

    private int currentSelectedIndex = -1;

    // Dynamic collectable tracking - items register themselves
    private Dictionary<string, List<Collectable>> registeredCollectables = new Dictionary<string, List<Collectable>>();

    // Item flags
    public bool hasTerminalInstaller = false;
    public bool hasHandgun = false;
    public bool hasConferenceRoomKey = false;
    public bool hasSalesRoomKey = false;
    public bool hasAccountingRoomKey = false;
    public bool hasMarcusOfficeKey = false;
    public bool hasOfficeRoomKey = false;
    public bool hasHammer = false;
    public bool hasMarker = false;
    public bool hasCoffeeCup = false;
    public bool hasCoffee = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeInventory();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeInventory()
    {
        currentInventoryItems = new Collectable[inventorySize];
    }

    private void Update()
    {
        InputManager();
    }

    private void InputManager()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectItem(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectItem(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectItem(2);
        if (Input.GetKeyDown(KeyCode.G)) DropItem();
    }

    #region Collectable Registration System

    /// <summary>
    /// Called by Collectable when it spawns/enables
    /// </summary>
    public void RegisterCollectable(Collectable collectable)
    {
        if (collectable == null)
            return;

        string itemName = collectable.itemName;

        if (!registeredCollectables.ContainsKey(itemName))
        {
            registeredCollectables[itemName] = new List<Collectable>();
        }

        if (!registeredCollectables[itemName].Contains(collectable))
        {
            registeredCollectables[itemName].Add(collectable);
            Debug.Log($"Registered {itemName} - Total instances: {registeredCollectables[itemName].Count}");
        }
    }

    /// <summary>
    /// Called by Collectable when it's destroyed/disabled
    /// </summary>
    public void UnregisterCollectable(Collectable collectable)
    {
        if (collectable == null)
            return;

        string itemName = collectable.itemName;

        if (registeredCollectables.ContainsKey(itemName))
        {
            registeredCollectables[itemName].Remove(collectable);
            Debug.Log($"Unregistered {itemName} - Remaining instances: {registeredCollectables[itemName].Count}");

            // Clean up empty lists
            if (registeredCollectables[itemName].Count == 0)
            {
                registeredCollectables.Remove(itemName);
            }
        }
    }

    #endregion

    #region Inventory Operations

    public void AddItemToInventory(Collectable item)
    {
        if (item == null)
        {
            Debug.LogWarning("Attempted to add null item to inventory");
            return;
        }

        int emptySlotIndex = FindFirstEmptySlot();
        if (emptySlotIndex == -1)
        {
            Debug.Log("Inventory is full!");
            return;
        }

        currentInventoryItems[emptySlotIndex] = item;
        UpdateSlotUI(emptySlotIndex, item);

        Debug.Log($"Added {item.itemName} to inventory");
    }

    public void RemoveItem(string itemName)
    {
        for (int i = 0; i < currentInventoryItems.Length; i++)
        {
            if (currentInventoryItems[i] != null && currentInventoryItems[i].itemName == itemName)
            {
                RemoveItemAtIndex(i);
                return;
            }
        }

        Debug.LogWarning($"Item {itemName} not found in inventory");
    }

    public bool IsInventoryFull()
    {
        return FindFirstEmptySlot() == -1;
    }

    private int FindFirstEmptySlot()
    {
        for (int i = 0; i < currentInventoryItems.Length; i++)
        {
            if (currentInventoryItems[i] == null)
                return i;
        }
        return -1;
    }

    #endregion

    #region Item Selection

    private void SelectItem(int index)
    {
        if (!IsValidIndex(index))
            return;

        Collectable item = currentInventoryItems[index];

        // Can't select empty slots
        if (item == null)
        {
            Debug.Log($"Slot {index} is empty");
            return;
        }

        // Toggle selection if clicking same slot
        if (currentSelectedIndex == index)
        {
            DeselectItem();
            return;
        }

        // Deselect previous item
        if (currentSelectedItem != null)
        {
            DeactivateItem(currentSelectedItem);
        }

        // Select new item
        currentSelectedIndex = index;
        currentSelectedItem = item;
        currentSelectedItemName = item.itemName;

        ActivateItem(item);
        UpdateAllSlotHighlights();

        Debug.Log($"Selected {item.itemName}");
    }

    private void DeselectItem()
    {
        if (currentSelectedItem == null)
            return;

        DeactivateItem(currentSelectedItem);

        currentSelectedItem = null;
        currentSelectedItemName = "";
        currentSelectedIndex = -1;

        UpdateAllSlotHighlights();

        Debug.Log("Deselected item");
    }

    #endregion

    #region Item Dropping

    private void DropItem()
    {
        if (currentSelectedItem == null)
        {
            Debug.Log("No item selected to drop");
            return;
        }

        RemoveItemAtIndex(currentSelectedIndex);
    }

    private void RemoveItemAtIndex(int index)
    {
        if (!IsValidIndex(index) || currentInventoryItems[index] == null)
            return;

        Collectable itemToRemove = currentInventoryItems[index];

        // Deactivate in world
        DeactivateItem(itemToRemove);

        // Clear from inventory
        currentInventoryItems[index] = null;

        // Clear UI
        ClearSlotUI(index);

        // Deselect if this was the selected item
        if (currentSelectedIndex == index)
        {
            currentSelectedItem = null;
            currentSelectedItemName = "";
            currentSelectedIndex = -1;
        }

        Debug.Log($"Removed {itemToRemove.itemName} from inventory");
    }

    #endregion

    #region World Item Activation

    private void ActivateItem(Collectable selectedItem)
    {
        if (selectedItem == null)
            return;

        string itemName = selectedItem.itemName;

        // Activate all instances of this item across all scenes
        if (registeredCollectables.ContainsKey(itemName))
        {
            foreach (Collectable item in registeredCollectables[itemName])
            {
                if (item != null && item.gameObject != null)
                {
                    item.gameObject.SetActive(true);
                }
            }
        }
    }

    private void DeactivateItem(Collectable currentItem)
    {
        if (currentItem == null)
            return;

        string itemName = currentItem.itemName;

        // Deactivate all instances of this item across all scenes
        if (registeredCollectables.ContainsKey(itemName))
        {
            foreach (Collectable item in registeredCollectables[itemName])
            {
                if (item != null && item.gameObject != null)
                {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }

    #endregion

    #region UI Management

    private void UpdateSlotUI(int index, Collectable item)
    {
        if (!IsValidIndex(index) || inventorySlots[index] == null)
            return;

        Transform slotTransform = inventorySlots[index].transform;
        if (slotTransform.childCount > 1)
        {
            GameObject imageSlot = slotTransform.GetChild(1).gameObject;
            Image slotImage = imageSlot.GetComponent<Image>();

            if (slotImage != null && item != null)
            {
                slotImage.sprite = item.itemIcon;
                slotImage.color = Color.white;
            }
        }
    }

    private void ClearSlotUI(int index)
    {
        if (!IsValidIndex(index) || inventorySlots[index] == null)
            return;

        Transform slotTransform = inventorySlots[index].transform;
        if (slotTransform.childCount > 1)
        {
            GameObject imageSlot = slotTransform.GetChild(1).gameObject;
            Image slotImage = imageSlot.GetComponent<Image>();

            if (slotImage != null)
            {
                slotImage.sprite = null;
                slotImage.color = new Color(0f, 0f, 0f, 0f);
            }
        }
    }

    private void UpdateAllSlotHighlights()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i] == null)
                continue;

            Image slotImage = inventorySlots[i].GetComponent<Image>();
            if (slotImage != null)
            {
                slotImage.color = (i == currentSelectedIndex)
                    ? new Color(255f / 255f, 218f / 255f, 35f / 255f)
                    : new Color(197f / 255f, 197f / 255f, 197f / 255f);
            }
        }
    }

    #endregion

    #region Helpers

    private bool IsValidIndex(int index)
    {
        return index >= 0 && index < currentInventoryItems.Length;
    }

    #endregion
}