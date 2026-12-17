using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Settings panel: volume slider, music toggle, quality dropdown. Opens and closes with an animation.
[RequireComponent(typeof(CanvasGroup))]
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    private const string QualityKey = "Quality";
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        float volume = PlayerPrefs.GetFloat(SoundManager.VolumeKey, 0.8f);
        bool musicOn = PlayerPrefs.GetInt(SoundManager.MusicKey, 1) == 1;
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());

        volumeSlider.SetValueWithoutNotify(volume);
        musicToggle.SetIsOnWithoutNotify(musicOn);
        qualityDropdown.SetValueWithoutNotify(quality);
        qualityDropdown.RefreshShownValue();
        QualitySettings.SetQualityLevel(quality);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        canvasGroup.DOKill();
        window.DOKill();
        canvasGroup.alpha = 0f;
        window.localScale = Vector3.one * 0.6f;
        canvasGroup.DOFade(1f, 0.25f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Close()
    {
        canvasGroup.interactable = false;
        canvasGroup.DOKill();
        window.DOKill();
        // Closing is faster than opening
        window.DOScale(0.8f, 0.15f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject);
        canvasGroup.DOFade(0f, 0.15f).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() => gameObject.SetActive(false));
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(SoundManager.VolumeKey, value);
    }

    public void SetMusic(bool on)
    {
        PlayerPrefs.SetInt(SoundManager.MusicKey, on ? 1 : 0);
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetMusicOn(on);
        }
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt(QualityKey, index);
    }
}
