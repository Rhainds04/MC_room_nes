using System.Collections;
using System.Collections.Generic;
using System.Xml;
using TMPro;
using UnityEngine;

public class DoorCodePanel : MonoBehaviour, IInteractable
{
    public bool isDoorUnlocked = false;
    private bool isTransitioning = false;
    private bool isOnCodePanel = false;

    public DoorController doorController;

    public float transitionDuration = 1f;
    public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    public TextMeshProUGUI displayPanelText;

    public Camera codePanelCamera;
    public Camera playerCamera;

    public PlayerController playerController;

    public Collider codePanelBlocker;

    // Variables pour stocker les positions initiales
    private Vector3 playerCamInitialPosition;
    private Quaternion playerCamInitialRotation;
    private Vector3 codePanelCamInitialPosition;
    private Quaternion codePanelCamInitialRotation;

    private CursorLockMode originalLockState;
    private bool originalCursorVisible;
    public GameObject playerCrossair;

    public string correctCode;

    private void Start()
    {
        codePanelCamInitialPosition = codePanelCamera.transform.position;
        codePanelCamInitialRotation = codePanelCamera.transform.rotation;
    }

    private void Update()
    {
        if (isOnCodePanel && !isTransitioning && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)))
        {
            StartCoroutine(StopUsingCodePanel());
        }
        if(isOnCodePanel && !isTransitioning)
        {
            ManageInputs();
        }
    }

    public void Interact()
    {
        if (!isTransitioning)
        {
            StartCoroutine(UseCodePanel());
        }
    }

    public IEnumerator UseCodePanel()
    {
        isTransitioning = true;
        isOnCodePanel = true;
        PlayerController.canPlayerWalk = false;
        PlayerController.canPlayerLook = false;

        //Capturer la position actuelle du PlayerCam
        playerCamInitialPosition = playerCamera.transform.position;
        playerCamInitialRotation = playerCamera.transform.rotation;

        playerCrossair.SetActive(false);
        originalLockState = Cursor.lockState;
        originalCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;

        gameObject.GetComponent<Interactable>().canInteract = false;

        yield return StartCoroutine(TransitionCamera(
            playerCamera,
            codePanelCamInitialPosition,
            codePanelCamInitialRotation
            ));

        isTransitioning = false;
    }

    public IEnumerator StopUsingCodePanel()
    {
        isTransitioning = true;
        isOnCodePanel = false;

        yield return StartCoroutine(TransitionCamera(
            playerCamera,
            playerCamInitialPosition,
            playerCamInitialRotation
            ));

        gameObject.GetComponent<Interactable>().canInteract = true;

        PlayerController.canPlayerWalk = true;
        PlayerController.canPlayerLook = true;
        Cursor.lockState = originalLockState;
        Cursor.visible = originalCursorVisible;
        playerCrossair.SetActive(true);

        isTransitioning = false;
    }
    private void ManageInputs()
    {
        if (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace))
        {
            if (displayPanelText.text.Length > 0)
            {
                displayPanelText.text = displayPanelText.text.Substring(0, displayPanelText.text.Length - 1);
            }
        }
        else
        {
            // Vérifie les touches Alpha0 -> Alpha9
            for (int i = 0; i <= 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha0 + i))
                {
                    displayPanelText.text += i.ToString();
                    break;
                }
            }
        }
        if(displayPanelText.text.Length == 4)
        {
            StartCoroutine(TryUnlockDoor());
        }
    }

    private IEnumerator TryUnlockDoor()
    {
        yield return new WaitForSeconds(1f);

        if(displayPanelText.text == correctCode)
        {
            yield return new WaitForSeconds(.5f);
            displayPanelText.text = "Correct";
            doorController.isDoorLocked = false;
            codePanelBlocker.enabled = true;
            yield return new WaitForSeconds(.5f);
            StartCoroutine(StopUsingCodePanel());
        }
        else
        {
            yield return new WaitForSeconds(1f);
            displayPanelText.text = "";
        }
    }

    private IEnumerator TransitionCamera(Camera cam, Vector3 targetPosition, Quaternion targetRotation)
    {
        Vector3 startPosition = cam.transform.position;
        Quaternion startRotation = cam.transform.rotation;

        float elapsedTime = 0f;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / transitionDuration;

            // Utiliser la courbe d'animation pour un mouvement plus naturel
            float smoothT = transitionCurve.Evaluate(t);

            // Interpoler position et rotation
            cam.transform.position = Vector3.Lerp(startPosition, targetPosition, smoothT);
            cam.transform.rotation = Quaternion.Lerp(startRotation, targetRotation, smoothT);

            yield return null;
        }

        // S'assurer que la position finale est exacte
        cam.transform.position = targetPosition;
        cam.transform.rotation = targetRotation;
    }

    public string GetInteractionPrompt()
    {
        string message = "";

        if (isTransitioning)
        {
            message = "";
        }
        else
        {
            message = "Code Panel (E)";
        }
        return message;
    }
}
