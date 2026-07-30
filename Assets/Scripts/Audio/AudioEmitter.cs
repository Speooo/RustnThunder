using System.Collections;
using UnityEngine;

public class AudioEmitter : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private AudioEmitterPool pool;

    public void Play(SoundDefinition sound)
    {
        if (sound == null) return;
        
        AudioClip clip = sound.GetRandomClip();

        if (clip == null) return;

        ApplySettings(sound);

        audioSource.clip = clip;
        audioSource.loop = sound.loop;
        
        audioSource.Play();
        StartCoroutine(ReturnAfter(clip));
    }

    public void Stop()
    {
        audioSource.Stop();
    }

    private void ApplySettings(SoundDefinition sound)
    {
        audioSource.volume = sound.GetRandomVolume();
        audioSource.pitch = sound.GetRandomPitch();
        audioSource.spatialBlend = sound.spatialBlend;
        audioSource.minDistance = sound.minDistance;
        audioSource.maxDistance = sound.maxDistance;
        audioSource.playOnAwake = sound.playOnAwake;
        audioSource.priority = sound.priority;
        audioSource.outputAudioMixerGroup = sound.mixerGroup;
    }

    public void AssignPool(AudioEmitterPool newPool)
    {
        pool = newPool;
    }

    private IEnumerator ReturnAfter(AudioClip clip)
    {
        yield return new WaitForSeconds(clip.length);

        if (pool != null)
            pool.Return(this);
    }
}
