using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ToggleCamera : MonoBehaviour, IInteractable
{
    private Camera objectCamera;
    private Camera playerCamera;

    [SerializeField] private string prompt;

    private void Start()
    {
        objectCamera = transform.GetChild(0).GetComponent<Camera>();
        playerCamera = GameObject.Find("Player/Camera").GetComponent<Camera>();
    }

    public string GetInteractionPrompt()
    {
        return prompt;
    }

    public void Interact()
    {
        StartCoroutine(SwitchCameras());
    }

    private IEnumerator SwitchCameras()
    {
        objectCamera.gameObject.SetActive(!objectCamera.gameObject.activeSelf);
        playerCamera.gameObject.SetActive(!playerCamera.gameObject.activeSelf);
        PlayerController.canPlayerLook = !PlayerController.canPlayerLook;
        PlayerController.canPlayerWalk = !PlayerController.canPlayerWalk;
        PlayerController.Instance.crossair.SetActive(playerCamera.gameObject.activeSelf);
        yield return null;
    }
}
