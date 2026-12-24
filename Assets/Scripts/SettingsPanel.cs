using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Settings: volume slider, music toggle, sounds toggle and quality dropdown. Every value is saved.
public class SettingsPanel : PopupPanel
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle soundsToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    private const string QualityKey = "Quality";

    private void Awake()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());

        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SoundManager.VolumeKey, 0.8f));
        musicToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(SoundManager.MusicKey, 1) == 1);
        soundsToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(SoundManager.SoundsKey, 1) == 1);
        qualityDropdown.SetValueWithoutNotify(quality);
        qualityDropdown.RefreshShownValue();
        if (quality != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(quality);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(SoundManager.VolumeKey, value);
    }

    public void SetMusic(bool on)
    {
        PlayerPrefs.SetInt(SoundManager.MusicKey, on ? 1 : 0);
        if (SoundManager.Instance != null) SoundManager.Instance.SetMusicOn(on);
    }

    public void SetSounds(bool on)
    {
        PlayerPrefs.SetInt(SoundManager.SoundsKey, on ? 1 : 0);
        if (SoundManager.Instance != null) SoundManager.Instance.SetSoundsOn(on);
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt(QualityKey, index);
    }
}
