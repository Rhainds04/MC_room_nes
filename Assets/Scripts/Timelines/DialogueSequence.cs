using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogueSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image blackScreen; // Image noire plein écran
    [SerializeField] private bool blackScreenActive = false;
    [SerializeField] private DialoguesController dialogueController;
    [SerializeField] private string dialogueKey = "introScene";

    [Header("Timing")]
    [SerializeField] private float blackScreenFadeOutDuration = 1.5f;
    [SerializeField] private float delayBeforeDialogue = 0.5f;

    [Header("Trigger")]
    [SerializeField] private bool playOnStart;
    [SerializeField] private bool playOnTriggerEnter;


    private void Start()
    {
        dialogueController.OnDialogueEnded += HandleDialogueEnded;

        if (playOnStart)
        {
            if(blackScreenActive)blackScreen.gameObject.SetActive(true);
            StartCoroutine(PLayDialogue(2f));
        }
    }

    private IEnumerator BlackScreenFade(bool fadeIn)
    {
        float startAlpha = fadeIn ? 1f : 0f;
        float endAlpha = fadeIn ? 0f : 1f;
        float duration = blackScreenFadeOutDuration;

        if(blackScreenActive) blackScreen.gameObject.SetActive(true);

        Color c = blackScreen.color;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, t / duration);
            blackScreen.color = c;
            yield return null;
        }

        c.a = endAlpha;
        blackScreen.color = c;

        if (fadeIn && blackScreenActive) blackScreen.gameObject.SetActive(false);
    }

    private IEnumerator PLayDialogue(float delay)
    {
        yield return new WaitForSeconds(delay);

        dialogueController.StartDialogue(dialogueKey);
    }

    private void HandleDialogueEnded()
    {
        if(blackScreenActive) StartCoroutine(BlackScreenFade(true));//fade out
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playOnTriggerEnter)
        {
            if (blackScreenActive) StartCoroutine(BlackScreenFade(false));//fade in
            StartCoroutine(PLayDialogue(2f));
        }
    }
}