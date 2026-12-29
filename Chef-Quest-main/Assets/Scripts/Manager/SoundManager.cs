using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;   // Background music
    public AudioSource sfxSource;     // Sound effects

    [Header("Audio Clips")]
    public AudioClip bgMusic;
    public AudioClip mergeSound;
    public AudioClip deliverSound;
    public AudioClip ClickSound;
    public AudioClip GameOverSound;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SoundVolumeKey = "SoundVolume";

    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 🔥 Persist between scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadVolumes();
        PlayMusic();
    }

    // 🎵 Play Background Music
    public void PlayMusic()
    {
        if (musicSource != null && bgMusic != null)
        {
            musicSource.clip = bgMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    // 🔊 Play Merge Sound
    public void PlayMerge()
    {
        PlaySFX(mergeSound);
    }

    // 🔊 Play Deliver Sound
    public void PlayDeliver()
    {
        PlaySFX(deliverSound);
    }

    public void PlayClick()
    {
        PlaySFX(ClickSound);
    }

    // 🔊 Generic SFX
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    public void PlayGameOver()
    {
        PlaySFX(GameOverSound);
    }
    // 🎚 Set Music Volume
    public void SetMusicVolume(float value)
    {
        if (musicSource != null)
            musicSource.volume = value;

        PlayerPrefs.SetFloat(MusicVolumeKey, value);
    }

    // 🎚 Set SFX Volume
    public void SetSoundVolume(float value)
    {
        if (sfxSource != null)
            sfxSource.volume = value;

        PlayerPrefs.SetFloat(SoundVolumeKey, value);
    }

    // 🔄 Load saved volumes
    private void LoadVolumes()
    {
        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float sound = PlayerPrefs.GetFloat(SoundVolumeKey, 1f);

        if (musicSource != null) musicSource.volume = music;
        if (sfxSource != null) sfxSource.volume = sound;
    }
}