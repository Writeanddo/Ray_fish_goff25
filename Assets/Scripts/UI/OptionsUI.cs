using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    [Header("Sliders")]
    public Slider sfxSlider;
    public Slider musicSlider;
    public Slider qualitySlider;

    void Start()
    {
        // Load saved values or defaults
        float sfxVol = PlayerPrefs.GetFloat("SFX_VOLUME", 1f);
        float musicVol = PlayerPrefs.GetFloat("MUSIC_VOLUME", 0.35f);
        int quality = PlayerPrefs.GetInt("QUALITY_LEVEL", QualitySettings.GetQualityLevel());

        sfxSlider.value = sfxVol;
        musicSlider.value = musicVol;
        qualitySlider.value = quality;

        AudioController.Instance.SetSFXVolume(sfxVol);
        AudioController.Instance.SetMusicVolume(musicVol);
        QualitySettings.SetQualityLevel(quality);
    }

    public void OnSFXSliderChanged(float value)
    {
        Debug.Log("SFX slider sent: " + value);
        AudioController.Instance.SetSFXVolume(value);
        PlayerPrefs.SetFloat("SFX_VOLUME", value);
    }

    public void OnMusicSliderChanged(float value)
    {
        AudioController.Instance.SetMusicVolume(value);
        PlayerPrefs.SetFloat("MUSIC_VOLUME", value);
    }

    public void OnQualitySliderChanged(float value)
    {
        int level = Mathf.RoundToInt(value);
        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt("QUALITY_LEVEL", level);
    }
}
