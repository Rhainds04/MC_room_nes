using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScenesController : MonoBehaviour
{
    public static ScenesController Instance;

    [Header("Default Settings")]
    [SerializeField] private Image blackScreen;

    [Header("Forest Settings")]
    [SerializeField] private ParticleSystem snowParticles;

    private void Awake()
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

    public void LoadScene(string sceneName)
    {
        StartCoroutine(sceneTransition(sceneName));
    }

    private IEnumerator sceneTransition(string sceneName)
    {
        blackScreen.color = new Color(0f, 0f, 0f, 0f);
        blackScreen.gameObject.SetActive(true);

        float fadeTime = 1f;
        float elapsedTime = 0f;

        while(elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / fadeTime);
            blackScreen.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        PlayerController.canPlayerLook = false;
        PlayerController.canPlayerWalk = false;

        switch (sceneName)
        {
            case "office":
                StartCoroutine(OfficeSceneSettings(sceneName));
                break;
            case "forest":
                StartCoroutine(ForestSceneSettings(sceneName));
                break;
            default:
                break;
        }
        yield return new WaitForSeconds(3f);
        fadeTime = 1f;
        elapsedTime = 0f;

        while(elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / fadeTime);
            blackScreen.color = new Color(0f, 0f, 0f, 1f - alpha);
            yield return null;
        }
        blackScreen.gameObject.SetActive(false);
        PlayerController.canPlayerLook = true;
        PlayerController.canPlayerWalk = true;
    }

    private IEnumerator ForestSceneSettings(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        yield return null;
        //background ambiance
        SoundManager.Instance.PlayBackground("ColdWindAmbiance");
        //particle system
        ParticleBlocker blocker = GameObject.Find("ParticleBlockerSystem").GetComponent<ParticleBlocker>();
        blocker.SetParticleSystem(snowParticles);
        snowParticles.gameObject.SetActive(true);
        //player settings
        PlayerController.Instance.gameObject.transform.localScale = new Vector3(.225f, .225f, .255f);
        PlayerController.Instance.gameObject.transform.position = new Vector3(215f, 32f, 438f);
        PlayerController.Instance.walkSpeed = 2.5f;
        PlayerController.Instance.runSpeed = 4.5f;
        PlayerController.Instance.crouchSpeed = 1.5f;
        //Unity events
        GameObject sceneGateway = GameObject.Find("sceneGateway");
        sceneGateway.GetComponent<Interactable>().onInteract.AddListener(() => LoadScene("office"));
    }

    private IEnumerator OfficeSceneSettings(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        yield return null;
        //background ambiance
        SoundManager.Instance.PlayBackground("OfficeAmbiance");
        //particle system
        snowParticles.gameObject.SetActive(false);
        //player settings
        PlayerController.Instance.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
        PlayerController.Instance.gameObject.transform.position = new Vector3(-61f, 7f, -1f);
        PlayerController.Instance.walkSpeed = 11f;
        PlayerController.Instance.runSpeed = 15f;
        PlayerController.Instance.crouchSpeed = 5f;
    }
}
