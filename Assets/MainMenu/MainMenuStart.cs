using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainMenuStart : MonoBehaviour
{
    [SerializeField] private ScreenFade fade;
    [SerializeField] private CanvasGroup menuButtons;
    [SerializeField] private string cutScene = "Cut Scene";

    private bool isStarting;

    public void Begin()
    {
        if (isStarting)
            return;

        if (!Application.CanStreamedLevelBeLoaded(cutScene))
        {
            Debug.LogError($"Cutscene '{cutScene}' is missing from the build scene list.", this);
            return;
        }

        isStarting = true;
        menuButtons.interactable = false;
        StartCoroutine(OpenCutScene());
    }

    private IEnumerator OpenCutScene()
    {
        yield return fade.FadeTo(1f);
        yield return SceneManager.LoadSceneAsync(cutScene);
    }
}
