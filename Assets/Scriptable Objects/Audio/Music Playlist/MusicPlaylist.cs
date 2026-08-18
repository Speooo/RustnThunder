using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MusicPlaylist", menuName = "Scriptable Objects/Audio/MusicPlaylist")]
public class MusicPlaylist : ScriptableObject
{
    public List<AudioClip> tracks;
}
