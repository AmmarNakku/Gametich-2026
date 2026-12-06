using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Text))]
public sealed class LoadingDots : MonoBehaviour
{
    [SerializeField, Min(0.05f)] private float secondsPerDot = 0.24f;

    private const string DotPattern = ". . .";
    private Text label;
    private string originalText;
    private Coroutine animationLoop;

    private void OnEnable()
    {
        label = GetComponent<Text>();
        originalText = label.text;
        int dotsStart = originalText.LastIndexOf(DotPattern, StringComparison.Ordinal);
        if (dotsStart < 0 || !label.supportRichText)
            return;

        string prefix = originalText.Substring(0, dotsStart);
        string suffix = originalText.Substring(dotsStart + DotPattern.Length);
        const string dimDot = "<color=#555555>.</color>";
        var frames = new[]
        {
            $"{prefix}. {dimDot} {dimDot}{suffix}",
            $"{prefix}{dimDot} . {dimDot}{suffix}",
            $"{prefix}{dimDot} {dimDot} .{suffix}"
        };
        animationLoop = StartCoroutine(Animate(frames));
    }

    private void OnDisable()
    {
        if (animationLoop == null)
            return;

        StopCoroutine(animationLoop);
        animationLoop = null;
        label.text = originalText;
    }

    private IEnumerator Animate(string[] frames)
    {
        var hold = new WaitForSecondsRealtime(secondsPerDot);
        while (true)
        {
            foreach (string frame in frames)
            {
                label.text = frame;
                yield return hold;
            }
        }
    }
}
