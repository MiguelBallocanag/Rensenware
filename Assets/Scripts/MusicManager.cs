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

    //remembers the song manually selected by the player
    private int manuallySelectedTrackIndex = -1;

    //only the first challenge uses the configured start time
    private bool firstChallengeStart = true;

    //tracks whether the challenge playlist is active
    private bool challengePlaylistActive = false;
    private bool currentTrackHasPlayed = false;

    public int CurrentChallengeTrackIndex => selectedTrackIndex;

    public int ChallengeTrackCount =>
        challengeTracks == null ? 0 : challengeTracks.Length;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = false;
    }

    private void Update()
    {
        if (!challengePlaylistActive ||
            challengeTracks == null ||
            challengeTracks.Length == 0)
        {
            return;
        }

        //dont advance tracks while the game is paused
        if (Time.timeScale == 0f || AudioListener.pause)
        {
            return;
        }

        if (audioSource.isPlaying)
        {
            currentTrackHasPlayed = true;
            return;
        }

        //wait until the current song has actually played
        if (!currentTrackHasPlayed)
        {
            return;
        }

        //move to the next song and loop through the playlist
        selectedTrackIndex =
            (selectedTrackIndex + 1) % challengeTracks.Length;

        StartSelectedChallengeTrack(0f);
    }

    //gets the song name for the pause menu dropdown
    public string GetChallengeTrackName(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= ChallengeTrackCount)
        {
            return "Unknown Track";
        }

        MusicTrack track = challengeTracks[trackIndex];

        if (track == null || track.clip == null)
        {
            return "Track " + (trackIndex + 1) + " (Unassigned)";
        }

        if (!string.IsNullOrEmpty(track.trackName))
        {
            return track.trackName;
        }

        return track.clip.name;
    }

    //plays the currently selected breakcore song
    public void PlayChallengeMusic()
    {
        if (challengeTracks == null ||
            challengeTracks.Length == 0)
        {
            return;
        }

        selectedTrackIndex = Mathf.Clamp(
            selectedTrackIndex,
            0,
            challengeTracks.Length - 1
        );

        float startTime = 0f;

        //skip the intro only on the first challenge
        if (firstChallengeStart &&
            challengeTracks[selectedTrackIndex] != null)
        {
            startTime =
                challengeTracks[selectedTrackIndex].startTime;
        }

        firstChallengeStart = false;

        StartSelectedChallengeTrack(startTime);
    }

    //plays a song without looping the individual audio clip
    private void StartSelectedChallengeTrack(float startTime)
    {
        if (challengeTracks == null ||
            challengeTracks.Length == 0)
        {
            StopMusic();
            return;
        }

        //skip any tracks with missing audio clips
        for (int i = 0; i < challengeTracks.Length; i++)
        {
            int index =
                (selectedTrackIndex + i) % challengeTracks.Length;

            MusicTrack track = challengeTracks[index];

            if (track == null || track.clip == null)
            {
                continue;
            }

            selectedTrackIndex = index;

            float actualStartTime =
                i == 0 ? startTime : 0f;

            PlayTrack(track.clip, actualStartTime, false);

            challengePlaylistActive = true;
            currentTrackHasPlayed = false;

            Debug.Log("Now playing: " + track.trackName);

            return;
        }

        StopMusic();
        Debug.LogWarning("No valid challenge tracks assigned.");
    }

    //restarts the playlist from the chosen song or track 1
    public void RestartChallengePlaylist()
    {
        firstChallengeStart = false;

        selectedTrackIndex = manuallySelectedTrackIndex >= 0
            ? manuallySelectedTrackIndex
            : 0;

        StartSelectedChallengeTrack(0f);
    }

    //stops challenge music and plays game over audio
    public void PlayGameOverMusic()
    {
        challengePlaylistActive = false;
        currentTrackHasPlayed = false;

        PlayTrack(gameOverSound, 0f, loopGameOverSound);
    }

    //for the future desktop music player application
    public void PlayDesktopMusic(AudioClip clip)
    {
        challengePlaylistActive = false;
        currentTrackHasPlayed = false;

        PlayTrack(clip, 0f, true);
    }

    //selects a song and remembers it for Retry
    public void SelectChallengeTrack(int trackIndex)
    {
        if (challengeTracks == null ||
            trackIndex < 0 ||
            trackIndex >= challengeTracks.Length ||
            challengeTracks[trackIndex] == null ||
            challengeTracks[trackIndex].clip == null)
        {
            return;
        }

        manuallySelectedTrackIndex = trackIndex;
        selectedTrackIndex = trackIndex;

        firstChallengeStart = false;

        StartSelectedChallengeTrack(0f);
    }

    public void StopMusic()
    {
        challengePlaylistActive = false;
        currentTrackHasPlayed = false;

        audioSource.Stop();
    }

    //shared function used by all music types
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
