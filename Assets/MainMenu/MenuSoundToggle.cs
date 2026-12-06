using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuSoundToggle : MonoBehaviour
{
    private const string MutedPreference = "PoorYabib.AudioMuted";

    [SerializeField] private Image icon;
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;
    [SerializeField] private Color mutedTint = new Color(0.48f, 0.48f, 0.48f, 1f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RestoreMasterVolume()
    {
        ApplyMasterVolume(PlayerPrefs.GetInt(MutedPreference, 0) != 0);
    }

    private void OnEnable()
    {
        UpdateIcon(PlayerPrefs.GetInt(MutedPreference, 0) != 0);
    }

    public void ToggleSound()
    {
        bool muted = PlayerPrefs.GetInt(MutedPreference, 0) == 0;
        PlayerPrefs.SetInt(MutedPreference, muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMasterVolume(muted);
        UpdateIcon(muted);
    }

    private static void ApplyMasterVolume(bool muted)
    {
        AudioListener.volume = muted ? 0f : 1f;
    }

    private void UpdateIcon(bool muted)
    {
        if (soundOn != null)
            icon.sprite = muted && soundOff != null ? soundOff : soundOn;

        icon.color = muted && soundOff == null ? mutedTint : Color.white;
    }
}
