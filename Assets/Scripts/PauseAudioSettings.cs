using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class PauseAudioSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Music Volume")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeValue;

    [Header("SFX Volume")]
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeValue;

    private void Start()
    {
        //load the saved volume settings
        float musicVolume =
            PlayerPrefs.GetFloat("MusicVolume", 75f);

        float sfxVolume =
            PlayerPrefs.GetFloat("SFXVolume", 80f);

        //update sliders without triggering their events
        musicVolumeSlider.SetValueWithoutNotify(musicVolume);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVolume);

        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
    }

    //changes music volume
    public void SetMusicVolume(float value)
    {
        float volume = ConvertToDecibels(value);

        audioMixer.SetFloat("MusicVolume", volume);

        musicVolumeValue.text =
            Mathf.RoundToInt(value) + "%";

        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    //changes sound effects volume
    public void SetSFXVolume(float value)
    {
        float volume = ConvertToDecibels(value);

        audioMixer.SetFloat("SFXVolume", volume);

        sfxVolumeValue.text =
            Mathf.RoundToInt(value) + "%";

        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    //converts a percentage into mixer decibels
    private float ConvertToDecibels(float value)
    {
        if (value <= 0f)
        {
            return -80f;
        }

        float normalizedVolume = value / 100f;

        return Mathf.Log10(normalizedVolume) * 20f;
    }
}
