using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 1f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 1f));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", 1f));
    }

    public void SetMusicVolume(float vol) => SetVolume("MusicVolume", vol);
    public void SetSFXVolume(float vol) => SetVolume("SFXVolume", vol);

    private void SetVolume(string group, float vol)
    {
        mixer.SetFloat(group, Mathf.Log10(Mathf.Clamp(vol, 0.0001f, 1f)) * 20f);
        PlayerPrefs.SetFloat(group, vol);
    }
}
