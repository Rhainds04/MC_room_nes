using TMPro;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Movement")]
    [SerializeField] public float walkSpeed;
    [SerializeField] public float runSpeed;
    [SerializeField] public float crouchSpeed;

    [Header("Gravity")]
    private float gravity = -19.62f;
    private float groundedGravity = -0.5f;

    [Header("Mouse Look")]
    private float maxLookAngle = 75f;
    private bool invertY = false;
    public GameObject crossair;

    [Header("Interaction")]
    private float interactionRange = 10f;

    // Private variables
    private CharacterController controller;
    public Camera playerCamera;
    private Vector3 velocity;
    private float xRotation = 0f;

    // Mouse sensitivity - controlled by menu
    [HideInInspector] public float mouseSensitivity = 4f;

    private Interactable currentInteractable;
    public TextMeshProUGUI interactionText;

    public static bool canPlayerWalk = true;
    public static bool canPlayerLook = true;
    public static bool isPlayerDead = false;


    private AudioSource audioSource;
    private AudioClip[] footstepWoodSounds;
    private AudioClip[] footstepCarpetSounds;
    private AudioClip[] footstepCeramicSounds;
    private string currentFootsteps = "";
    private float footstepTimer = 0f;
    private float footstepInterval = 0.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        footstepWoodSounds = Resources.LoadAll<AudioClip>("Sounds/footsteps/woodFloor");
        footstepCarpetSounds = Resources.LoadAll<AudioClip>("Sounds/footsteps/carpetFloor");
        footstepCeramicSounds = Resources.LoadAll<AudioClip>("Sounds/footsteps/ceramicFloor");

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleInput();
        CheckForInteractables();
        if(Instance.enabled) HandleMouseLook();
        HandleMovement();
    }

    void HandleInput()
    {
        //Interaction Input
        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            InteractWithObject();
        }
    }

    void HandleMouseLook()
    {
        if (!canPlayerLook) return;

        if (Cursor.lockState != CursorLockMode.Locked) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        if (invertY) mouseY = -mouseY;

        // Rotate player horizontally
        transform.Rotate(Vector3.up * mouseX);

        // Rotate camera vertically
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if(hit.gameObject.CompareTag("CarpetFloor"))
            {
                currentFootsteps = "CarpetFloor";
            }
            else if (hit.gameObject.CompareTag("WoodFloor"))
            {
                currentFootsteps = "WoodFloor";
            }
            else if (hit.gameObject.CompareTag("CeramicFloor"))
            {
                currentFootsteps = "CeramicFloor";
            }
        }
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = canPlayerWalk ? Input.GetAxis("Horizontal") : 0f;
        float vertical = canPlayerWalk ? Input.GetAxis("Vertical") : 0f;

        // Check if running
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && canPlayerWalk;
        float speed = isRunning ? runSpeed : walkSpeed;

        // Move direction (horizontal movement only)
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        move = Vector3.ClampMagnitude(move, 1f) * speed;

        // Handle footstep sounds
        bool isMoving = (horizontal != 0 || vertical != 0) && controller.isGrounded && canPlayerWalk;
        if (isMoving)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                switch (currentFootsteps)
                {
                    case "CarpetFloor":
                        PlayFootstepSound(footstepCarpetSounds);
                        audioSource.volume = 0.15f;//ajustment based on default volume level
                        break;
                    case "WoodFloor":
                        PlayFootstepSound(footstepWoodSounds);
                        audioSource.volume = 1f;//ajustment based on default volume level
                        break;
                    case "CeramicFloor":
                        PlayFootstepSound(footstepCeramicSounds);
                        audioSource.volume = .1f;//ajustment based on default volume level
                        break;
                }
                footstepInterval = isRunning ? 0.4f : 0.6f;
                footstepTimer = footstepInterval;
            }
        }

        // Handle gravity
        if (controller.isGrounded)
        {
            velocity.y = groundedGravity;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        // Combine horizontal movement with vertical velocity
        Vector3 finalMovement = move + velocity;

        // Move the character
        if(canPlayerWalk) controller.Move(finalMovement * Time.deltaTime);
    }

    void PlayFootstepSound(AudioClip[] footstepSounds)
    {
        if (footstepSounds != null && footstepSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length);
            audioSource.clip = footstepSounds[randomIndex];
            audioSource.Play();
        }
    }

    void CheckForInteractables()
    {
        // Cast a ray from the camera center
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionRange))
        {

            Interactable interactable = hit.collider.GetComponent<Interactable>();
            if (interactable != null && interactable.canInteract)
            {
                currentInteractable = interactable;
                if (!playerCamera.isActiveAndEnabled)
                {
                    interactionText.gameObject.SetActive(false);
                }
                else
                {
                    interactionText.gameObject.SetActive(true);
                }
                interactionText.text = currentInteractable.GetPrompt();
            }
            else
            {
                currentInteractable = null;
                interactionText.gameObject.SetActive(false);
            }
        }
        else
        {
            currentInteractable = null;
            interactionText.gameObject.SetActive(false);

        }
    }

    void InteractWithObject()
    {
        if (currentInteractable != null)
        {
            currentInteractable.TriggerInteraction();
        }
    }

    // Methods for menu system
    public void SetMouseSensitivity(float newSensitivity)
    {
        mouseSensitivity = newSensitivity;
    }
}