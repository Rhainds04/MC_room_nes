using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchBackgroungSound : MonoBehaviour
{
    [SerializeField] private string soundManagerSoundName;
    [SerializeField] private string defaultSoundName = "OfficeAmbiance";
    [SerializeField] private float fadeDuration = 1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(changeBackgroundSound(soundManagerSoundName));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(changeBackgroundSound(defaultSoundName));
        }
    }

    private IEnumerator changeBackgroundSound(string newSound)
    {
        SoundManager soundManager = FindObjectOfType<SoundManager>();
        if (soundManager == null)
        {
            yield break;
        }

        AudioSource audioSource = soundManager.GetBackgroundAudioSource();
        if (audioSource == null)
        {
            yield break;
        }

        float currentVolume = audioSource.volume;

        // Fade out current sound if playing
        if (audioSource.isPlaying)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(currentVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }
            audioSource.volume = 0f;
        }

        // Get the target volume for the new sound before playing it
        float targetVolume = soundManager.GetBackgroundSoundVolume(newSound);

        // Play new sound
        soundManager.PlayBackground(newSound);

        // Fade in new sound
        audioSource.volume = 0f;
        float elapsed2 = 0f;
        while (elapsed2 < fadeDuration)
        {
            elapsed2 += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, targetVolume, elapsed2 / fadeDuration);
            yield return null;
        }
        audioSource.volume = targetVolume;
    }
}