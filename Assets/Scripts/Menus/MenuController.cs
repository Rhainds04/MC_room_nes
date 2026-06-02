using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Button PlayButton;
    [SerializeField] private Button OptionsButton;
    [SerializeField] private Button ExitButton;

    private void Start()
    {
        if(PlayButton != null) PlayButton.onClick.AddListener(LoadGame);
        if (OptionsButton != null) OptionsButton.onClick.AddListener(OpenSettings);
        if (ExitButton != null) ExitButton.onClick.AddListener(ExitGame);


    }

    public void LoadGame()
    {
        Debug.Log("Yessir lesgoo!!");
        ScenesController.Instance.LoadScene("office");
    }

    private void OpenSettings()
    {
        Debug.Log("Opening Settings...");
    }

    private void ExitGame()
    {
        Debug.Log("Exiting Game...");
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
