using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUIScreenMode : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private Toggle toggle;

    private void Start()
    {
        dropdown.onValueChanged.AddListener(OnScreenModeChanged);
        dropdown.SetValueWithoutNotify(GetDropdownIndex(Screen.fullScreenMode));

        toggle.onValueChanged.AddListener(OnVsyncChanged);
        toggle.isOn = SaveSystem.CurrentSave.settings.vSync;

        QualitySettings.vSyncCount = SaveSystem.CurrentSave.settings.vSync ? 1 : 0;
    }

    private void OnScreenModeChanged(int index)
    {
        FullScreenMode mode = GetModeFromIndex(index);
        SaveSystem.CurrentSave.settings.screenMode = mode;

        Screen.fullScreenMode = mode;
    }

    private void OnVsyncChanged(bool enabled)
    {
        SaveSystem.CurrentSave.settings.vSync = enabled;

        QualitySettings.vSyncCount = enabled ? 1 : 0;
    }

    private FullScreenMode GetModeFromIndex(int index)
    {
        switch (index)
        {
            case 0: return FullScreenMode.ExclusiveFullScreen;
            case 1: return FullScreenMode.FullScreenWindow;
            case 2: return FullScreenMode.MaximizedWindow;
            case 3: return FullScreenMode.Windowed;
            default: return FullScreenMode.FullScreenWindow;
        }
    }

    private int GetDropdownIndex(FullScreenMode mode)
    {
        switch (mode)
        {
            case FullScreenMode.ExclusiveFullScreen: return 0;
            case FullScreenMode.FullScreenWindow: return 1;
            case FullScreenMode.MaximizedWindow: return 2;
            case FullScreenMode.Windowed: return 3;
            default: return 1;
        }
    }
}
