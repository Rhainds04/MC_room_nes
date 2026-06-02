using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorLockTriggerCollider : MonoBehaviour
{
    public DoorController doorController;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorController.playerOnLockCollider = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorController.playerOnLockCollider = false;
        }
    }
}
