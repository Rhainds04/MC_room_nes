using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable
{
    private Animator animator;
    public bool isDoorOpened;
    private Quaternion initialRotation;
    public float openAngle;

    [Header("Locked Door Setup")]
    public bool isDoorLocked;
    [SerializeField] private string doorName;
    private bool firstInteractionDone = false;
    public bool playerOnLockCollider = false;

    [Header("Ajar Door Setup")]
    [SerializeField] private bool isDoorAjar = false;
    [SerializeField] private float ajarAngle = 15f;
    private bool wasAjarOpening = false;

    [Header("Elevator Door Setup")]
    [SerializeField] private bool isElevatorDoor = false;

    [Header("Door Sounds")]
    private AudioSource audioSource;
    [SerializeField] private bool scarySoundOnFirstOpening = false;
    [SerializeField] private AudioClip doorOpen, doorClose, doorLocked;

    [Header("Auto close")]
    [SerializeField] private bool autoClose = false;
    [SerializeField] private float autoCloseDelay = 3f;


    private void Start()
    {
        initialRotation = transform.rotation;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (isDoorAjar)
        {
            isDoorOpened = false;
            animator.enabled = false;
            transform.rotation = initialRotation * Quaternion.Euler(0, ajarAngle, 0);
        }
        else
        {
            animator.SetBool("IsOpen", isDoorOpened);
        }
    }

    public void Interact()
    {
        UseDoor();
    }

    private void PlaySoundEffect(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }

    public string GetInteractionPrompt()
    {
        string interactionText = 
            firstInteractionDone && isDoorLocked 
                ? "Unlock Door (E)" 
                : isDoorAjar
                    ? "Open Door (E)"
                    : isDoorOpened 
                        ? "Close Door (E)" 
                        : "Open Door (E)";
        return interactionText;

    }

    public void UseDoor()
    {
        if (isDoorLocked)
        {
            if ((playerOnLockCollider && firstInteractionDone) 
                || (doorName == "ConferenceRoomDoor2" && InventoryManager.Instance.hasConferenceRoomKey) 
                || (doorName == "SalesDoor" && InventoryManager.Instance.hasSalesRoomKey)
                || (doorName == "Office1Door" && InventoryManager.Instance.hasOfficeRoomKey)
                || (doorName == "AccountingDoor" && InventoryManager.Instance.hasAccountingRoomKey)
                || (doorName == "PeteOfficeDoor" && InventoryManager.Instance.hasMarcusOfficeKey))
            {
                isDoorLocked = false;
                isDoorOpened = !isDoorOpened;
                animator.SetBool("IsOpen", isDoorOpened);
                PlaySoundEffect(doorOpen);
                if(scarySoundOnFirstOpening) FindObjectOfType<SoundManager>().Play("scaryTransition1");
            }
            else
            {
                if (!firstInteractionDone) firstInteractionDone = true;
                PlaySoundEffect(doorLocked);
            }
        }
        else
        {
            if (isDoorAjar)
            {
                wasAjarOpening = true;
                isDoorAjar = false;
                isDoorOpened = true;

                animator.enabled = true;
                animator.SetBool("IsOpen", true);
                PlaySoundEffect(doorOpen);
            }
            else
            {
                if (!firstInteractionDone)
                {
                    firstInteractionDone = true;
                    if (scarySoundOnFirstOpening) FindObjectOfType<SoundManager>().Play("scaryTransition1");
                }
                isDoorOpened = !isDoorOpened;
                animator.SetBool("IsOpen", isDoorOpened);
                PlaySoundEffect(isDoorOpened ? doorOpen : doorClose);
            }
        }

    }

    public void OnAnimationFrame(float progress)
    {
        float startAngle = wasAjarOpening ? ajarAngle : 0f;
        float currentAngle = isDoorOpened
            ? Mathf.Lerp(startAngle, openAngle, progress)
            : Mathf.Lerp(openAngle, 0f, progress);

        transform.rotation = initialRotation * Quaternion.Euler(0, currentAngle, 0);

        if (progress >= 1f && wasAjarOpening) wasAjarOpening = false;
    }
}