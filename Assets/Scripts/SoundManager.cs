using UnityEngine;

// Plays music and sound effects. One instance survives scene changes.
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource sliceSource;

    [Header("Clips")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip slice;
    [SerializeField] private AudioClip splat;
    [SerializeField] private AudioClip combo;
    [SerializeField] private AudioClip bomb;
    [SerializeField] private AudioClip powerUp;
    [SerializeField] private AudioClip orderUp;
    [SerializeField] private AudioClip wrong;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip loadDone;

    public const string VolumeKey = "MasterVolume";
    public const string MusicKey = "MusicOn";
    public const string SoundsKey = "SoundsOn";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        SetMusicOn(PlayerPrefs.GetInt(MusicKey, 1) == 1);
        SetSoundsOn(PlayerPrefs.GetInt(SoundsKey, 1) == 1);
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void SetMusicOn(bool on)
    {
        musicSource.mute = !on;
    }

    public void SetSoundsOn(bool on)
    {
        sfxSource.mute = !on;
        sliceSource.mute = !on;
    }

    // The pitch changes a little every time, so many slices in a row do not sound like a machine
    public void PlaySlice(float volume)
    {
        sliceSource.pitch = Random.Range(0.9f, 1.12f);
        sliceSource.PlayOneShot(slice, volume);
    }

    public void PlaySplat() { sfxSource.PlayOneShot(splat, 0.8f); }
    public void PlayClick() { sfxSource.PlayOneShot(click); }
    public void PlayCombo() { sfxSource.PlayOneShot(combo); }
    public void PlayBomb() { sfxSource.PlayOneShot(bomb); }
    public void PlayPowerUp() { sfxSource.PlayOneShot(powerUp); }
    public void PlayOrderUp() { sfxSource.PlayOneShot(orderUp); }
    public void PlayWrong() { sfxSource.PlayOneShot(wrong); }
    public void PlayWin() { sfxSource.PlayOneShot(win); }
    public void PlayLose() { sfxSource.PlayOneShot(lose); }
    public void PlayLoadDone() { sfxSource.PlayOneShot(loadDone); }
}
