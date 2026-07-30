using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioEmitterPool pool;

    [SerializeField] private AudioMixer mixer;

    private void Awake()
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
        SetVolume("MusicVolume", SaveSystem.CurrentSave.settings.musicVolume);
        SetVolume("UIVolume", SaveSystem.CurrentSave.settings.uiVolume);
    }

    private void SetVolume(string param, float value)
    {
        value = Mathf.Max(value, 0.01f);
        mixer.SetFloat(param, Mathf.Log10(value) * 20f);
    }

    public static void PlayAtPosition(SoundDefinition sound, Vector3 position)
    {
        Instance.InternalPlay(sound, position);
    }

    private void InternalPlay(SoundDefinition sound, Vector3 position)
    {
        AudioEmitter emitter = pool.Get();
        emitter.transform.position = position;
        emitter.Play(sound);
    }
}
