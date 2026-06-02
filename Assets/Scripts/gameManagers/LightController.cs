using System.Collections;
using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Flickering Settings")]
    [SerializeField] private bool enableFlickering = false;
    [SerializeField] private float minFlickerInterval = 2f;
    [SerializeField] private float maxFlickerInterval = 8f;
    [SerializeField] private float flickerDuration = 0.3f;
    [SerializeField] private int minFlickerCount = 2;
    [SerializeField] private int maxFlickerCount = 5;

    public bool IsLightBroken;

    public Light lightComponent;
    private float originalLightIntensity;
    private MeshRenderer meshRenderer;
    private Material lightMaterial;
    public Material brokenLightMaterial;
    private Color originalColor;

    private void Start()
    {
        // Get components
        meshRenderer = GetComponent<MeshRenderer>();

        // Store original light intensity
        if (lightComponent != null)
        {
            originalLightIntensity = lightComponent.intensity;
        }

        // Store original material color
        if (meshRenderer != null && meshRenderer.material != null)
        {
            lightMaterial = meshRenderer.material;
            originalColor = lightMaterial.color;
        }

        if (enableFlickering)
        {
            StartCoroutine(FlickerRoutine());
        }

        if (IsLightBroken)
        {
            BrokenLight();
        }
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Wait for random interval before next flicker
            float waitTime = Random.Range(minFlickerInterval, maxFlickerInterval);
            yield return new WaitForSeconds(waitTime);

            // Start flickering
            yield return StartCoroutine(FlickerEffect());
        }
    }

    private IEnumerator FlickerEffect()
    {
        // Random flicker count for unpredictability
        int flickerCount = Random.Range(minFlickerCount, maxFlickerCount + 1);

        for (int i = 0; i < flickerCount; i++)
        {
            // Turn off light and mute audio
            SetLightState(false);

            yield return new WaitForSeconds(flickerDuration * Random.Range(0.3f, 0.7f));

            // Turn on light and unmute audio
            SetLightState(true);

            yield return new WaitForSeconds(flickerDuration * Random.Range(0.2f, 0.5f));
        }

        // Ensure light is on after flickering
        SetLightState(true);
    }

    private void SetLightState(bool isOn)
    {
        // Control Light component
        if (lightComponent != null && lightMaterial != null)
        {
            if (isOn)
            {
                lightComponent.intensity = originalLightIntensity;
                lightMaterial.color = Color.white;

            }
            else
            {
                lightComponent.intensity = 0f;
                lightMaterial.color = new Color(79f / 255f, 79f / 255f, 79f / 255f, 1f);

            }
        }
    }

    private void BrokenLight()
    {
        lightComponent.intensity = 0f;
        lightMaterial.color = new Color(20f / 255f, 20f / 255f, 20f / 255f, 1f);
        lightMaterial.mainTexture = brokenLightMaterial.mainTexture;
    }
}