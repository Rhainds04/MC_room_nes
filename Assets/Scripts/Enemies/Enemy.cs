using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class Enemy : MonoBehaviour, IInteractable
{
    [Header("Core Settings")]
    [SerializeField] private float health = 100f;
    [SerializeField] private bool lookAtPlayer;

    [Header("Components")]
    private Transform player;
    private DialoguesController dialoguesController;

    [Header("Interaction")]
    private bool isFirstInteraction = true;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        dialoguesController = GetComponent<DialoguesController>();
    }

    private void Update()
    {
        if (lookAtPlayer && player != null)
        {
            LookAtPlayer();
        }
    }

    private void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = targetRotation;
        }
    }

    public void Interact()
    {
        if (isFirstInteraction)
        {
            isFirstInteraction = false;
            dialoguesController.StartDialogue(dialoguesController.nextDialogue);
        }
        else
        {
            dialoguesController.nextDialogue = "secondVisit";
            dialoguesController.StartDialogue(dialoguesController.nextDialogue);
        }
    }

    public string GetInteractionPrompt()
    {
        return isFirstInteraction ? dialoguesController.dialogueData.tempName + "(E)" : dialoguesController.dialogueData.characterName + "(E)";
    }
}