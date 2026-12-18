using UnityEngine;

// Plays music and sound effects. One instance survives scene changes.
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip slice;
    [SerializeField] private AudioClip splat;
    [SerializeField] private AudioClip bomb;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip loadDone;

    public const string VolumeKey = "MasterVolume";
    public const string MusicKey = "MusicOn";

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
        // Playtest fix: quieter mix (testers found the sounds too loud)
        musicSource.volume = 0.3f;
        sfxSource.volume = 0.7f;
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.mute = PlayerPrefs.GetInt(MusicKey, 1) == 0;
        musicSource.Play();
    }

    public void SetMusicOn(bool on)
    {
        musicSource.mute = !on;
    }

    public void PlayClick() { Play(click); }
    public void PlaySlice() { Play(slice); }
    public void PlaySplat() { Play(splat); }
    public void PlayBomb() { Play(bomb); }
    public void PlayWin() { Play(win); }
    public void PlayLose() { Play(lose); }
    public void PlayLoadDone() { Play(loadDone); }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
