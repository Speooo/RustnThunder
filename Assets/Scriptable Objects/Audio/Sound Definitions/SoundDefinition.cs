using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "SoundDefinition", menuName = "Scriptable Objects/Audio/Sound Definition")]
public class SoundDefinition : ScriptableObject
{
    [Header("Clips")]
    public AudioClip[] clips;

    [Header("Volume")]
    public float volume = 1f;
    public Vector2 volumeRandom = new Vector2(0.95f, 1f);

    [Header("Pitch")]
    public Vector2 pitchRandom = new Vector2(0.95f, 1.05f);

    [Header("Spatial Blend")]
    [Range(0f, 1f)]
    public float spatialBlend = 1f;

    [Header("Distance")]
    public float minDistance = 5f;
    public float maxDistance = 100f;

    [Header("Rules")]
    public bool loop;
    public bool playOnAwake;

    [Header("Priority")]
    [Range(0, 256)]
    public int priority = 128;

    [Header("Mixer Group")]
    public AudioMixerGroup mixerGroup;

    [Header("Cooldown")]
    public float cooldown = 0f;


    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Length == 0)
            return null;

        return clips[Random.Range(0, clips.Length)];
    }

    public float GetRandomPitch()
    {
        return Random.Range(pitchRandom.x, pitchRandom.y);
    }

    public float GetRandomVolume()
    {
        return volume * Random.Range(volumeRandom.x, volumeRandom.y);
    }
}
