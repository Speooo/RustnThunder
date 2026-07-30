using System;
using UnityEngine;

[Serializable]
public class PlayerGameSettings
{
    // gameplay
    

    // video
    public FullScreenMode screenMode = FullScreenMode.ExclusiveFullScreen;
    public bool vSync = true;
    public int resolutionIndex = 0;

    // sound
    public float masterVolume = 1f;
    public float sfxVolume = 1f;
    public float musicVolume = 1f;
    public float uiVolume = 1f;
}
