using System.Collections;
using UnityEngine;

public class WoodPlank : MonoBehaviour
{
    public int totalScrews = 4;
    private int removedScrews = 0;
    private bool hasFallen = false;
    private Rigidbody rb;

    public PlanksController controller;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnScrewRemoved()
    {
        removedScrews++;

        if (!hasFallen && removedScrews >= totalScrews)
        {
            hasFallen = true;
            Fall();
            controller.OnPlankFallen();
        }
    }

    private void Fall()
    {
        rb.isKinematic = false;
        StartCoroutine(DeletePlank());
    }

    private IEnumerator DeletePlank()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();

        yield return new WaitForSeconds(3f);

        float interval = 0.4f; // starting blink delay
        int blinks = 10;        // total blink count

        for (int i = 0; i < blinks; i++)
        {
            mesh.enabled = !mesh.enabled;
            yield return new WaitForSeconds(interval);

            // Each blink gets faster
            interval *= 0.7f;
        }

        // Make sure it's off at the end
        mesh.enabled = false;
        gameObject.SetActive(false);
    }

}
