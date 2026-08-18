using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public MusicManager Music => music;

    [SerializeField] private AudioEmitterPool pool;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private MusicManager music;

    public void Initialise()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        InitialiseMixer();
    }

    private void InitialiseMixer()
    {
        SetVolume("MasterVolume", SaveSystem.CurrentSave.settings.masterVolume);
        SetVolume("SfxVolume", SaveSystem.CurrentSave.settings.sfxVolume);
        SetVolume("MusicVolume", MusicManager.MusicVolumeMultiplier * SaveSystem.CurrentSave.settings.musicVolume);
        SetVolume("UIVolume", SaveSystem.CurrentSave.settings.uiVolume);
    }

    public void SetVolume(string param, float value)
    {
        if (value <= 0f)
        {
            mixer.SetFloat(param, -80f);
            return;
        }
        
        mixer.SetFloat(param, Mathf.Log10(value) * 20f);
    }

    public static void PlayAtPosition(SoundDefinition sound, Vector3 position)
    {
        Instance.InternalPlay(sound, position);
    }

    private void InternalPlay(SoundDefinition sound, Vector3 position)
    {
        var emitter = pool.Get();
        emitter.transform.position = position;
        emitter.Play(sound);
    }
}
