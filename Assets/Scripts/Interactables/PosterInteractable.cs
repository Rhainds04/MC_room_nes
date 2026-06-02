using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poster : MonoBehaviour, IInteractable
{
    public string posterText;
    public string GetInteractionPrompt()
    {
        return posterText;
    }

    public void Interact()
    {
        //nothing for noewww
    }
}
