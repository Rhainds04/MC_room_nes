using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class personalComputer : MonoBehaviour, IInteractable
{
    private bool isTerminalInstalled = false;
    private bool hasInstaller;
    private bool isOnComputer = false;
    private bool isTransitioning = false;

    public RawImage playerRightHand;
    private bool playerRightHandIsActive;

    public RawImage screen;
    public RawImage currentApp;
    public TextMeshProUGUI text01;
    public RawImage image01;
    public RawImage terminalIcon;

    public Sprite[] loadingImages;
    public Sprite rawWindowImage;

    public Camera computerCam;
    public Camera playerCam;

    [Header("Transition Settings")]
    public float transitionDuration = 1f;
    public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private CursorLockMode originalLockState;
    private bool originalCursorVisible;
    public GameObject playerCrossair;

    // Variables pour stocker les positions initiales
    private Vector3 playerCamInitialPosition;
    private Quaternion playerCamInitialRotation;
    private Vector3 computerCamInitialPosition;
    private Quaternion computerCamInitialRotation;

    private void Start()
    {
        hasInstaller = InventoryManager.Instance.hasTerminalInstaller;

        // Stocker seulement la position initiale de la computer cam (elle ne bouge jamais)
        computerCamInitialPosition = computerCam.transform.position;
        computerCamInitialRotation = computerCam.transform.rotation;

    }

    private void Update()
    {
        if (isOnComputer && !isTransitioning && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)))
        {
            StartCoroutine(StopUsingComputer());
        }
        if (!isTerminalInstalled)
        {
            hasInstaller = InventoryManager.Instance.hasTerminalInstaller;
        }
    }

    public void Interact()
    {
        if (!isTransitioning)
        {
            StartCoroutine(UseComputer());
        }
    }

    private IEnumerator UseComputer()
    {
        isTransitioning = true;
        isOnComputer = true;
        PlayerController.canPlayerWalk = false;

        // Capturer la position actuelle du player cam (là où le joueur se trouve)
        playerCamInitialPosition = playerCam.transform.position;
        playerCamInitialRotation = playerCam.transform.rotation;

        playerCrossair.SetActive(false);
        originalLockState = Cursor.lockState;
        originalCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playerRightHandIsActive = playerRightHand.gameObject.activeSelf;
        playerRightHand.gameObject.SetActive(false);

        // Transition de la player cam vers la computer cam
        yield return StartCoroutine(TransitionCamera(
            playerCam,
            computerCamInitialPosition,
            computerCamInitialRotation
        ));

        // Une fois la transition terminée, activer la computer cam et désactiver la player cam
        computerCam.gameObject.SetActive(true);
        playerCam.gameObject.SetActive(false);

        isTransitioning = false;

        if (hasInstaller && !isTerminalInstalled)
        {
            StartCoroutine(TerminalInstall());
        }
    }

    private IEnumerator StopUsingComputer()
    {
        isTransitioning = true;
        isOnComputer = false;

        // Positionner la computer cam à sa position actuelle
        computerCam.transform.position = computerCamInitialPosition;
        computerCam.transform.rotation = computerCamInitialRotation;

        // Activer la computer cam pour la transition et désactiver la vraie computer cam
        playerCam.gameObject.SetActive(true);
        computerCam.gameObject.SetActive(false);

        // Transition de la computer cam vers la player cam
        yield return StartCoroutine(TransitionCamera(
            playerCam,
            playerCamInitialPosition,
            playerCamInitialRotation
        ));

        PlayerController.canPlayerWalk = true;
        Cursor.lockState = originalLockState;
        Cursor.visible = originalCursorVisible;
        playerCrossair.SetActive(true);
        playerRightHand.gameObject.SetActive(playerRightHandIsActive);

        isTransitioning = false;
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

    private IEnumerator TerminalInstall()
    {
        InventoryManager.Instance.hasTerminalInstaller = false;

        yield return new WaitForSeconds(1f);
        currentApp.texture = rawWindowImage.texture;
        image01.texture = loadingImages[0].texture;
        currentApp.gameObject.SetActive(true);
        image01.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);
        image01.texture = loadingImages[1].texture;

        yield return new WaitForSeconds(1.5f);
        image01.texture = loadingImages[2].texture;

        yield return new WaitForSeconds(1f);
        image01.gameObject.SetActive(false);
        text01.gameObject.SetActive(true);
        text01.text = "Installation successfully \ncompleted";
        terminalIcon.gameObject.SetActive(true);

        yield return new WaitForSeconds(.6f);
        text01.gameObject.SetActive(false);
        currentApp.gameObject.SetActive(false);

        isTerminalInstalled = true;
    }

    public string GetInteractionPrompt()
    {
        string message = "";

        if (isTransitioning)
        {
            message = "";
        }
        else if (hasInstaller && !isTerminalInstalled)
        {
            message = "Install Terminal (E)";
        }
        else
        {
            message = "Computer (E)";
        }
        return message;
    }

    public void OnTerminalIconClick()
    {
        if (isOnComputer && isTerminalInstalled && !isTransitioning)
        {
            Debug.Log("Terminal clicked!");
        }
    }

    public void OnDesktopClick()
    {
        if (isOnComputer && !isTransitioning)
        {
            Debug.Log("Desktop clicked!");
        }
    }
}