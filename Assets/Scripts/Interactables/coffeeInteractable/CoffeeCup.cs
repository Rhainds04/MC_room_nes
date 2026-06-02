using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CoffeeCup : MonoBehaviour, IInteractable
{
    public GameObject[] coffeeCupPile;
    public bool isCupPile = false;
    public float cupNumber;

    private string interactionPrompt;

    public string GetInteractionPrompt()
    {
        interactionPrompt = InventoryManager.Instance.hasCoffeeCup ? "" : "Take cup! (E)";
        return interactionPrompt;
    }

    public void Interact()
    {
        if (InventoryManager.Instance.hasCoffeeCup) return;

        if(isCupPile && coffeeCupPile != null && coffeeCupPile.Length > 0)
        {
            for(int i = coffeeCupPile.Length - 1; i >= 0; i--)
            {
                if(coffeeCupPile[i].gameObject.activeSelf != false)
                {
                    coffeeCupPile[i].gameObject.SetActive(false);
                    InventoryManager.Instance.hasCoffeeCup = true;
                    break;
                }
            }
        }
        else
        {
            gameObject.SetActive(false);
            InventoryManager.Instance.hasCoffeeCup = true;
        }
    }
}
