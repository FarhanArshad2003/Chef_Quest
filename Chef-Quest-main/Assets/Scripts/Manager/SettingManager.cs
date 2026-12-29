using UnityEngine;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
    [Header("Sliders")]
    public Slider musicSlider;
    public Slider soundSlider;


    private const string MusicVolumeKey = "MusicVolume";
    private const string SoundVolumeKey = "SoundVolume";

    private float currentMusicVolume = 1;
    private float currentSoundVolume = 1;

    private void Awake()
    {
        LoadSettings();
        SetupSliders();
      
    }

    private void SetupSliders()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
            musicSlider.value = currentMusicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (soundSlider != null)
        {
            soundSlider.onValueChanged.RemoveListener(OnSoundSliderChanged);
            soundSlider.value = currentSoundVolume;
            soundSlider.onValueChanged.AddListener(OnSoundSliderChanged);
        }
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);

        if (soundSlider != null)
            soundSlider.onValueChanged.RemoveListener(OnSoundSliderChanged);
    }

    public void OnMusicSliderChanged(float value)
    {
        currentMusicVolume = Mathf.Clamp01(value);

        if (SoundManager.Instance != null)
            SoundManager.Instance.SetMusicVolume(currentMusicVolume);
    }

    public void OnSoundSliderChanged(float value)
    {
        currentSoundVolume = Mathf.Clamp01(value);

        if (SoundManager.Instance != null)
            SoundManager.Instance.SetSoundVolume(currentSoundVolume);
    }

    public void SaveSettings()
    {
        SoundManager.Instance.PlayClick();
        PlayerPrefs.SetFloat(MusicVolumeKey, currentMusicVolume);
        PlayerPrefs.SetFloat(SoundVolumeKey, currentSoundVolume);
        PlayerPrefs.Save();
        UIManager.Instance.settingPanel.SetActive(false);
    }

    public void LoadSettings()
    {
        currentMusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        currentSoundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, 1f);
    }

  

   
}
