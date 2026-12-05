
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [System.Serializable]
    public class MusicTrack
    {
        public string trackName;
        public AudioClip clip;

        [Min(0f)]
        public float startTime;
    }

    [Header("Challenge Music")]
    [SerializeField] private MusicTrack[] challengeTracks;

    [Header("Game Over Audio")]
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private bool loopGameOverSound = true;

    private AudioSource audioSource;
    private int selectedTrackIndex = 0;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = false;
    }

    // Plays the currently selected breakcore song.
    public void PlayChallengeMusic()
    {
        if (challengeTracks == null ||
            challengeTracks.Length == 0)
        {
            return;
        }

        MusicTrack track = challengeTracks[selectedTrackIndex];

        if (track == null)
        {
            return;
        }

        PlayTrack(track.clip, track.startTime, true);
    }

    // Stops challenge music and plays game over audio.
    public void PlayGameOverMusic()
    {
        PlayTrack(gameOverSound, 0f, loopGameOverSound);
    }

    // For the future desktop music player application.
    public void PlayDesktopMusic(AudioClip clip)
    {
        PlayTrack(clip, 0f, true);
    }

    // For the future pause menu song selection.
    public void SelectChallengeTrack(int trackIndex)
    {
        if (challengeTracks == null ||
            trackIndex < 0 ||
            trackIndex >= challengeTracks.Length)
        {
            return;
        }

        selectedTrackIndex = trackIndex;

        PlayChallengeMusic();
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }

    // Shared function used by all music types.
    private void PlayTrack(AudioClip clip,
                           float startTime,
                           bool loop)
    {
        audioSource.Stop();

        if (clip == null)
        {
            return;
        }

        audioSource.clip = clip;
        audioSource.loop = loop;

        if (startTime < 0f || startTime >= clip.length)
        {
            startTime = 0f;
        }

        audioSource.timeSamples = Mathf.Clamp(
            Mathf.RoundToInt(startTime * clip.frequency),
            0,
            clip.samples - 1
        );

        audioSource.Play();
    }
}
