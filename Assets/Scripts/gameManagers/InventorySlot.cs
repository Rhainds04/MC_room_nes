using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Image slotBackground;
    [SerializeField] private Image itemIcon;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(197f / 255f, 197f / 255f, 197f / 255f);
    [SerializeField] private Color highlightColor = new Color(255f / 255f, 218f / 255f, 35f / 255f);

    public void SetItem(Collectable item)
    {
        if (item == null || itemIcon == null)
            return;

        itemIcon.sprite = item.itemIcon;
        itemIcon.color = Color.white;
        itemIcon.enabled = true;
    }

    public void ClearSlot()
    {
        if (itemIcon == null)
            return;

        itemIcon.sprite = null;
        itemIcon.color = new Color(0, 0, 0, 0);
        itemIcon.enabled = false;
    }

    public void SetHighlight(bool highlighted)
    {
        if (slotBackground == null)
            return;

        slotBackground.color = highlighted ? highlightColor : normalColor;
    }
}