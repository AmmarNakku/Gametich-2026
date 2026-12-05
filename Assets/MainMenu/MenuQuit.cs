using System.Collections;
using UnityEngine;

public sealed class MenuQuit : MonoBehaviour
{
    [SerializeField] private AudioSource exitSound;
    [SerializeField, Min(0f)] private float exitDelay = 0.4f;

    private bool isQuitting;

    public void Quit()
    {
        if (isQuitting)
            return;

        isQuitting = true;
        if (exitSound != null && exitSound.clip != null && exitSound.volume > 0f
            && AudioListener.volume > 0f && exitDelay > 0f)
        {
            exitSound.Play();
            StartCoroutine(QuitAfterSound());
            return;
        }

        ExitGame();
    }

    private IEnumerator QuitAfterSound()
    {
        yield return new WaitForSecondsRealtime(exitDelay);
        ExitGame();
    }

    private static void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
