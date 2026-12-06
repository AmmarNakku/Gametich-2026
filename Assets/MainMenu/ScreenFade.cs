using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
public sealed class ScreenFade : MonoBehaviour
{
    [SerializeField, Min(0f)] private float duration = 0.55f;

    public IEnumerator FadeTo(float target)
    {
        var group = GetComponent<CanvasGroup>();
        float start = group.alpha;
        group.blocksRaycasts = true;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.Clamp01(elapsed / duration);
            group.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }

        group.alpha = target;
        group.blocksRaycasts = target > 0f;
    }
}
