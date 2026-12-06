using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

[DisallowMultipleComponent]
[RequireComponent(typeof(VideoPlayer))]
public sealed class CutScenePlayer : MonoBehaviour
{
    [SerializeField] private ScreenFade fade;
    [SerializeField] private string loadingScene = "Loading Screen";

    private VideoPlayer player;
    private bool isLeaving;

    private void Awake()
    {
        player = GetComponent<VideoPlayer>();
    }

    private void OnEnable()
    {
        player.prepareCompleted += PlayPreparedVideo;
        player.frameReady += RevealFirstFrame;
        player.loopPointReached += Finish;
        player.errorReceived += HandleVideoError;
    }

    private void Start()
    {
        if (player.clip == null)
        {
            HandleVideoError(player, "No Video Clip is assigned.");
            return;
        }

        player.sendFrameReadyEvents = true;
        player.Prepare();
    }

    private void OnDisable()
    {
        player.prepareCompleted -= PlayPreparedVideo;
        player.frameReady -= RevealFirstFrame;
        player.loopPointReached -= Finish;
        player.errorReceived -= HandleVideoError;
        player.sendFrameReadyEvents = false;
    }

    private void PlayPreparedVideo(VideoPlayer source)
    {
        source.Play();
    }

    private void RevealFirstFrame(VideoPlayer source, long frame)
    {
        source.sendFrameReadyEvents = false;
        source.frameReady -= RevealFirstFrame;
        StartCoroutine(fade.FadeTo(0f));
    }

    private void HandleVideoError(VideoPlayer source, string message)
    {
        Debug.LogError($"Could not play the intro. {message}", this);
        Finish(source);
    }

    private void Finish(VideoPlayer source)
    {
        if (isLeaving)
            return;

        if (!Application.CanStreamedLevelBeLoaded(loadingScene))
        {
            Debug.LogError($"Loading scene '{loadingScene}' is missing from the build scene list.", this);
            return;
        }

        isLeaving = true;
        SceneManager.LoadSceneAsync(loadingScene);
    }
}
