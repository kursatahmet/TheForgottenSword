using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioSettings : MonoBehaviour
{
    private const string MasterVolumeKey = "MasterVolume";

    [Header("Audio Settings")]
    public AudioMixer mainAudioMixer;
    public Slider masterSlider;

    void Start()
    {
        if (mainAudioMixer == null || masterSlider == null) return;

        float startVolume;
        if (PlayerPrefs.HasKey(MasterVolumeKey))
            startVolume = PlayerPrefs.GetFloat(MasterVolumeKey);
        else
            mainAudioMixer.GetFloat("MasterVol", out startVolume);

        masterSlider.value = startVolume;
        SetMasterVolume(startVolume);
    }

    public void SetMasterVolume(float volume)
    {
        mainAudioMixer.SetFloat("MasterVol", volume);
    }

    /// <summary> Writes the current (unconfirmed) setting to PlayerPrefs. Bound to the Confirm button. </summary>
    public void SaveSettings()
    {
        if (masterSlider == null) return;

        PlayerPrefs.SetFloat(MasterVolumeKey, masterSlider.value);
        PlayerPrefs.Save();
    }
}