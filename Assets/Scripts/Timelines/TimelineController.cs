using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimelineController : MonoBehaviour
{
    [Header("Activator type")]
    [SerializeField] private bool isTriggerActivator;
    [SerializeField] private bool isInteractionActivator;
    [SerializeField] private bool isCollectableActivator;

    [Header("Deactivator type")]
    [SerializeField] private bool stopTimelineOnInteract;

    [Header("Default setup")]
    public PlayableDirector PlayableDirector;
    public Camera Camera;
    private Camera PlayerCamera;

    private void Start()
    {
        PlayerCamera = GameObject.Find("Player").transform.GetChild(0).GetComponent<Camera>();
    }

    public void OnInteractableTriggered()
    {
        Debug.Log("Called");
        if(isInteractionActivator && PlayableDirector != null)
        {
            Debug.Log("Executed");
            PlayableDirector.Play();
        }
        else if(stopTimelineOnInteract && PlayableDirector != null)
        {
            PlayableDirector.Stop();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && isTriggerActivator)
        {
            this.GetComponent<Collider>().enabled = false;
            PlayableDirector.Play();
            if (Camera != null) StartCoroutine(SwitchCameras(3f));
        }
    }

    private IEnumerator SwitchCameras(float displayTime)
    {
        yield return new WaitForSeconds(2f);
        PlayerCamera.gameObject.SetActive(false);
        Camera.gameObject.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        Camera.gameObject.SetActive(false);
        PlayerCamera.gameObject.SetActive(true);
    }
}
