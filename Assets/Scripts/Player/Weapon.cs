using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite idleSprite;
    public Sprite[] shotSprites;

    [Header("Shooting Settings")]
    public float frameRate = 30f;
    public float shootCooldown = 0.3f;
    public float damageAmount;

    [Header("Weapon Bob Settings")]
    [Range(1f, 50f)]
    public float bobAmount = 10f; // UI uses pixels, so bigger values
    [Range(1f, 30f)]
    public float bobFrequency = 10f;
    [Range(1f, 20f)]
    public float bobSmooth = 10f;

    [Header("Weapon Sway Settings")]
    [Range(1f, 30f)]
    public float swayAmount = 5f; // UI sway in pixels
    [Range(1f, 10f)]
    public float swaySmooth = 5f;

    [Header("Recoil Settings")]
    [Range(1f, 50f)]
    public float recoilAmount = 15f; // Recoil strength in pixels

    [Header("References")]
    public CharacterController characterController;

    private RawImage rawImage;
    private SpriteRenderer spriteRenderer;
    private RectTransform rectTransform;
    private bool isUI;
    private bool canShoot = true;

    // Bob variables
    private Vector2 startPosition;
    private bool isMoving = false;
    private float bobTimer = 0f;

    // Sway variables
    private Vector2 swayTarget;

    void Start()
    {
        rawImage = GetComponent<RawImage>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rectTransform = GetComponent<RectTransform>();
        isUI = rawImage != null && rectTransform != null;

        // Store initial position
        if (isUI)
        {
            startPosition = rectTransform.anchoredPosition;
        }
        else
        {
            startPosition = transform.localPosition;
        }

        // Auto-find CharacterController if not assigned
        if (characterController == null)
        {
            characterController = FindObjectOfType<CharacterController>();
        }

        SetSprite(idleSprite);
    }

    private void Update()
    {
        // Handle shooting
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartCoroutine(ShotSequence());
        }

        // Handle weapon bob and sway
        CheckMovement();
        ApplyWeaponBob();
        ApplyWeaponSway();
    }

    private void CheckMovement()
    {
        // Check for movement input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        float inputMagnitude = new Vector3(horizontal, 0, vertical).magnitude;

        // Check if grounded
        bool isGrounded = characterController != null ? characterController.isGrounded : true;

        isMoving = inputMagnitude > 0.1f && isGrounded;
    }

    private void ApplyWeaponBob()
    {
        Vector2 targetPosition = startPosition;

        if (isMoving)
        {
            // Update bob timer
            bobTimer += Time.deltaTime * bobFrequency;

            // Calculate bob offset
            Vector2 bobOffset = Vector2.zero;
            bobOffset.y = Mathf.Sin(bobTimer) * bobAmount;
            bobOffset.x = Mathf.Cos(bobTimer * 0.5f) * bobAmount * 0.3f;

            targetPosition = startPosition + bobOffset;
        }
        else
        {
            // Gradually reset bob timer when not moving
            bobTimer = Mathf.Lerp(bobTimer, 0f, Time.deltaTime * 2f);
        }

        // Apply position based on UI or 3D
        if (isUI)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPosition, bobSmooth * Time.deltaTime);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, bobSmooth * Time.deltaTime);
        }
    }

    private void ApplyWeaponSway()
    {
        // Get mouse input for sway
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Calculate sway based on mouse movement
        swayTarget.x = -mouseX * swayAmount;
        swayTarget.y = -mouseY * swayAmount;

        // Apply sway to position
        Vector2 currentPos = isUI ? rectTransform.anchoredPosition : (Vector2)transform.localPosition;
        Vector2 swayPosition = currentPos + swayTarget;

        if (isUI)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, swayPosition, swaySmooth * Time.deltaTime);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, swayPosition, swaySmooth * Time.deltaTime);
        }

        // Gradually return sway to zero
        swayTarget = Vector2.Lerp(swayTarget, Vector2.zero, Time.deltaTime * swaySmooth);
    }

    public void PlayShotAnimation()
    {
        if (canShoot && gameObject.activeSelf)
            StartCoroutine(ShotSequence());
    }

    private IEnumerator ShotSequence()
    {
        if (!canShoot) yield break;

        canShoot = false;

        // Add recoil effect
        StartCoroutine(RecoilEffect());

        // Play shot animation
        float frameTime = 1f / frameRate;
        for (int i = 0; i < shotSprites.Length; i++)
        {
            SetSprite(shotSprites[i]);
            yield return new WaitForSeconds(frameTime);
        }

        SetSprite(idleSprite);
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;
    }

    private IEnumerator RecoilEffect()
    {
        // Store original position
        Vector2 originalPos = startPosition;

        // Apply recoil (move weapon up and slightly to the side)
        Vector2 recoilOffset = new Vector2(Random.Range(-2f, 2f), recoilAmount);

        Vector2 recoilPos = originalPos + recoilOffset;

        // Apply immediate recoil
        if (isUI)
        {
            rectTransform.anchoredPosition = recoilPos;
        }
        else
        {
            transform.localPosition = recoilPos;
        }

        // Wait for recoil duration
        yield return new WaitForSeconds(0.05f);

        // Restore original position over time
        float recoilRecoveryTime = 0.15f;
        float elapsed = 0f;

        while (elapsed < recoilRecoveryTime)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / recoilRecoveryTime;

            Vector2 currentRecoilPos = isUI ? rectTransform.anchoredPosition : (Vector2)transform.localPosition;
            Vector2 lerpedPos = Vector2.Lerp(currentRecoilPos, originalPos, progress);

            if (isUI)
            {
                rectTransform.anchoredPosition = lerpedPos;
            }
            else
            {
                transform.localPosition = lerpedPos;
            }

            yield return null;
        }

        // Ensure we're back to original position
        if (isUI)
        {
            rectTransform.anchoredPosition = originalPos;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }

    private void SetSprite(Sprite sprite)
    {
        if (sprite == null) return;

        if (isUI && rawImage != null)
        {
            rawImage.texture = sprite.texture;
            Rect rect = sprite.rect;
            rawImage.uvRect = new Rect(
                rect.x / sprite.texture.width,
                rect.y / sprite.texture.height,
                rect.width / sprite.texture.width,
                rect.height / sprite.texture.height
            );
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }
}