using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightsManager : MonoBehaviour
{
    public GameObject[] Lights;

    private void Start()
    {
        StartCoroutine(DingDong());
    }

    private IEnumerator DingDong()
    {
        while (true)
        {
            foreach(GameObject gameObject in Lights)
            {
                gameObject.SetActive(false);
            }

            yield return new WaitForSeconds(1.5f);

            foreach (GameObject gameObject in Lights)
            {
                gameObject.SetActive(true);
            }

            yield return new WaitForSeconds(1.5f);

        }
    }
}
