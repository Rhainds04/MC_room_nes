using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ToggleObjectActivation : MonoBehaviour, IInteractable
{
    [SerializeField] private bool activate;
    [SerializeField] private float delay;
    [SerializeField] private bool deactivateToggleObject;
    [SerializeField] private GameObject[] targetObject;
    [SerializeField] private AudioClip soundEffect;
    private AudioSource audioSource;
    [SerializeField] private Camera displayCamera;
    private Camera playerCamera;
    private Vector3 initialPlayerCamPosition;
    private Quaternion initialPlayerCamRotation;


    [Header("Activator Type")]
    [SerializeField] private bool TriggerExitActivator;
    [SerializeField] private bool TriggerEnterActivator;
    [SerializeField] private bool OnAwakeActivator;
    [SerializeField] private bool OnInteractActivator;

    [Header("Interact Settings")]
    [SerializeField] private Collectable itemNeeded;

    private void Start()
    {
        if (soundEffect != null)
        {
            gameObject.AddComponent<AudioSource>();
            audioSource = GetComponent<AudioSource>();
            audioSource.clip = soundEffect;
        }
        playerCamera = PlayerController.Instance.playerCamera;
    }

    private void Awake()
    {
        if (OnAwakeActivator)
        {
            StartCoroutine(SetObjectState());
        }
    }

    public void Interact()
    {
        if (OnInteractActivator)
        {
            if (itemNeeded == null)
            {
                StartCoroutine(SetObjectState());
            }

            Collectable currentCollectable = InventoryManager.Instance.currentSelectedItem;
            if(currentCollectable != null && currentCollectable == itemNeeded)
            {
                StartCoroutine(SetObjectState());
            }
        }
    }

    public string GetInteractionPrompt()
    {
        return null;
    }

    private IEnumerator CameraToTarget(Camera targetCamera)
    {
        Transform playerCamTransform = playerCamera.transform;
        Transform objectCamTransform = targetCamera.transform;

        Vector3 startPos = playerCamTransform.position;
        Quaternion startRot = playerCamTransform.rotation;
        Vector3 targetPos;
        Quaternion targetRot;

        if(targetCamera == displayCamera)
        {
            targetPos = objectCamTransform.position;
            targetRot = objectCamTransform.rotation;
        }
        else
        {
            targetPos = initialPlayerCamPosition;
            targetRot = initialPlayerCamRotation;
        }


        // Disable controls when moving TO the display camera
        if (targetCamera == displayCamera)
        {
            PlayerController.canPlayerLook = false;
            PlayerController.canPlayerWalk = false;
        }

        const float duration = 1.0f;
        const float invDuration = 1.0f / duration;

        // Move to target (one-time transition)
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float normalized = t * invDuration;
            float smooth = normalized * normalized * (3f - 2f * normalized);

            playerCamTransform.position = Vector3.Lerp(startPos, targetPos, smooth);
            playerCamTransform.rotation = Quaternion.Slerp(startRot, targetRot, smooth);

            yield return null;
        }

        // Ensure we're exactly at the target
        playerCamTransform.position = targetPos;
        playerCamTransform.rotation = targetRot;

        // Re-enable controls when moving BACK to the player camera
        if (targetCamera == playerCamera)
        {
            PlayerController.canPlayerLook = true;
            PlayerController.canPlayerWalk = true;
        }
    }

    private IEnumerator SetObjectState()
    {
        if(delay != 0) yield return new WaitForSeconds(delay);

        if (displayCamera != null)
        {
            initialPlayerCamPosition = playerCamera.transform.position;
            initialPlayerCamRotation = playerCamera.transform.rotation;
            yield return StartCoroutine(CameraToTarget(displayCamera));
        }

        if (activate)
        {
            foreach(GameObject target in targetObject)
            {
                target.SetActive(true);
            }
        }
        else
        {
            foreach (GameObject target in targetObject)
            {
                target.SetActive(false);
            }
        }

        if (soundEffect != null)
        {
            audioSource.Play();
            yield return new WaitForSeconds(soundEffect.length);
        }

        if (displayCamera != null) yield return StartCoroutine(CameraToTarget(playerCamera));

        Debug.Log(deactivateToggleObject);
        if (deactivateToggleObject) gameObject.GetComponent<Collider>().enabled = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (TriggerExitActivator)
        {
            StartCoroutine(SetObjectState());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (TriggerEnterActivator)
        {
            StartCoroutine(SetObjectState());
        }
    }
}
