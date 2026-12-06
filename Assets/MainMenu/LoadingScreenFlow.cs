using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LoadingScreenFlow : MonoBehaviour
{
    [SerializeField, Min(0f)] private float displaySeconds = 5f;
    [SerializeField, Tooltip("Scene name or path from the active build scene list.")]
    private string gameplayScene = "Gameplay";

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(displaySeconds);

        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogError($"Gameplay scene '{gameplayScene}' is missing from the build scene list.", this);
            yield break;
        }

        yield return SceneManager.LoadSceneAsync(gameplayScene);
    }
}
