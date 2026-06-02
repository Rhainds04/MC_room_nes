using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Range(0.001f, 1f)]
    public float Amount = 0.02f; // Reduced default amount
    [Range(1f, 30f)]
    public float Frequency = 10.0f;
    [Range(10f, 100f)]
    public float Smooth = 10.0f;

    [Header("References")]
    public CharacterController characterController; // Reference to player's CharacterController

    private Vector3 startPos;
    private bool isMoving = false;

    public void Start()
    {
        startPos = transform.localPosition;

        if (characterController == null)
        {
            Transform player = transform.parent; // This should be the Player object
            if (player != null)
            {
                characterController = player.GetComponent<CharacterController>();
            }
        }
    }

    public void Update()
    {
        if(PlayerController.canPlayerWalk && PlayerController.canPlayerLook)
        {
            CheckForHeadBobTrigger();
            ApplyHeadBob();
        }
    }

    private void CheckForHeadBobTrigger()
    {
        float inputMagnitude = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).magnitude;
        bool hasInput = inputMagnitude > 0.1f;
        bool isGrounded = characterController != null ? characterController.isGrounded : true;

        isMoving = hasInput && isGrounded;
    }

    private void ApplyHeadBob()
    {
        Vector3 targetPosition;

        if (isMoving)
        {
            targetPosition = startPos + GetHeadBobOffset();
        }
        else
        {
            targetPosition = startPos;
        }

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Smooth * Time.deltaTime);
    }

    private Vector3 GetHeadBobOffset()
    {
        Vector3 offset = Vector3.zero;

        offset.y = Mathf.Sin(Time.time * Frequency) * Amount;

        offset.x = Mathf.Cos(Time.time * Frequency * 0.5f) * Amount * 0.5f;

        return offset;
    }
}