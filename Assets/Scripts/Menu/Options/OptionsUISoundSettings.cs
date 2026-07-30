using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionsUISoundSettings : MonoBehaviour
{
    private enum AudioType
    {
        MasterVolume,
        SfxVolume,
        MusicVolume,
        UIVolume
    }

    [SerializeField] private Slider slider;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string mixerParameter;
    [SerializeField] private AudioType audioType;

    private void Start()
    {
        slider.onValueChanged.AddListener(OnSliderChanged);
        slider.value = GetSavedValue();
    }

    private void OnSliderChanged(float value)
    {
        ApplyVolume(value);
        SaveValue(value);
    }

    private void ApplyVolume(float value)
    {
        value = Mathf.Max(value, 0.01f);
        mixer.SetFloat(mixerParameter, Mathf.Log10(value) * 20f);
    }

    private float GetSavedValue()
    {
        switch (audioType)
        {
            case AudioType.MasterVolume:
                return SaveSystem.CurrentSave.settings.masterVolume;
            case AudioType.SfxVolume:
                return SaveSystem.CurrentSave.settings.sfxVolume;
            case AudioType.MusicVolume:
                return SaveSystem.CurrentSave.settings.musicVolume;
            case AudioType.UIVolume:
                return SaveSystem.CurrentSave.settings.uiVolume;
            default:
                return SaveSystem.CurrentSave.settings.masterVolume;
        }
    }

    private void SaveValue(float value)
    {
        switch (audioType)
        {
            case AudioType.MasterVolume:
                SaveSystem.CurrentSave.settings.masterVolume = value;
                break;
            case AudioType.SfxVolume:
                SaveSystem.CurrentSave.settings.sfxVolume = value;
                break;
            case AudioType.MusicVolume:
                SaveSystem.CurrentSave.settings.musicVolume = value;
                break;
            case AudioType.UIVolume:
                SaveSystem.CurrentSave.settings.uiVolume = value;
                break;
            default:
                SaveSystem.CurrentSave.settings.masterVolume = value;
                break;
        }
    }
}
