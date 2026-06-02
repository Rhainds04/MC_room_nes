using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coffeMachineController : MonoBehaviour, IInteractable
{
    private bool isCoffeeReady;
    private bool isMakingCoffee;
    public GameObject coffeeCup;
    public GameObject coffeeCupCover;
    private AudioSource coffeeCupAudioSource;
    public AudioClip makeCoffeeSound;

    private string interactionPrompt;

    private void Start()
    {
       coffeeCupAudioSource = GetComponent<AudioSource>();
    }
    public string GetInteractionPrompt()
    {
        interactionPrompt = isMakingCoffee 
                                ? "" 
                                : isCoffeeReady && !InventoryManager.Instance.hasCoffee 
                                    ? "Take coffee (E)" 
                                    : InventoryManager.Instance.hasCoffeeCup && !isCoffeeReady
                                        ? "Make a coffee (E)" 
                                        : InventoryManager.Instance.hasCoffee
                                            ? ""
                                            : "Take a cup first!";
        return interactionPrompt;
    }

    public void Interact()
    {
        if (InventoryManager.Instance.hasCoffeeCup && !isCoffeeReady && !isMakingCoffee)
        {
            StartCoroutine(PrepareCoffee());
        }
        else if (!InventoryManager.Instance.hasCoffee && isCoffeeReady)
        {
            GetCoffee();
        }
    }

    private IEnumerator PrepareCoffee()
    {
        isMakingCoffee = true;
        coffeeCup.SetActive(true);
        InventoryManager.Instance.hasCoffeeCup = false;
        yield return new WaitForSeconds(1f);
        PlayMakeCoffeeAudio();
        yield return new WaitForSeconds(makeCoffeeSound.length);
        coffeeCupCover.SetActive(true);
        isMakingCoffee = false;
        isCoffeeReady = true;
    }

    private void GetCoffee()
    {
        InventoryManager.Instance.hasCoffee = true;
        coffeeCupCover.SetActive(false);
        coffeeCup.SetActive(false);
        isCoffeeReady = false;
    }

    private void PlayMakeCoffeeAudio()
    {
        coffeeCupAudioSource.clip = makeCoffeeSound;
        coffeeCupAudioSource.Play();
    }
}
