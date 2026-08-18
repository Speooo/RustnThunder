using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip mainTheme;
    [SerializeField] private MusicPlaylist playlist;

    public const float MusicVolumeMultiplier = 0.15f;
    
    private const float FadeDuration = 2f;

    private readonly List<AudioClip> shuffledTracks = new();
    private AudioSource source;

    private int currentTrack = 0;
    private Coroutine trackRoutine;
    private bool nextTrackRequested;
    private bool isSplashTheme = false;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayMainMenuTheme()
    {
        isSplashTheme = true;

        PlayNextTrack();
    }

    public void PlayNextTrack()
    {
        if (shuffledTracks.Count == 0) Shuffle();
        
        if (trackRoutine == null)
            trackRoutine = StartCoroutine(PlayMusicRoutine());
        else
            nextTrackRequested = true;
    }

    public void StopMusic()
    {
        StartCoroutine(StopMusicRoutine());
    }

    private IEnumerator PlayMusicRoutine()
    {
        while (true)
        {
            source.clip = isSplashTheme ? mainTheme : shuffledTracks[currentTrack];

            yield return FadeIn(FadeDuration);

            while (source.isPlaying && source.time < source.clip.length - FadeDuration)
            {
                if (nextTrackRequested)
                    break;
            
                yield return null;
            }

            nextTrackRequested = false;
            isSplashTheme = false;
        
            yield return FadeOut(FadeDuration);
            
            currentTrack++;

            if (currentTrack >= shuffledTracks.Count)
            {
                currentTrack = 0;
                Shuffle();
            }
        }
    }

    private IEnumerator FadeIn(float duration)
    {
        source.volume = 0f;
        source.Play();

        var t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            source.volume = t / duration;

            yield return null;
        }

        source.volume = 1f;
    }

    private IEnumerator FadeOut(float duration)
    {
        var t = duration;

        while (t > 0)
        {
            t -= Time.deltaTime;
            source.volume = t / duration;

            yield return null;
        }
        
        source.volume = 0;
        source.Stop();
    }

    private IEnumerator StopMusicRoutine()
    {
        yield return FadeOut(1);
        
        if (trackRoutine != null)
            StopCoroutine(trackRoutine);
        
        trackRoutine = null;
    }
    
    // fisher yates shuffle - interesting stuff lol
    private void Shuffle()
    {
        shuffledTracks.Clear();
        shuffledTracks.AddRange(playlist.tracks);
        
        for (var i = shuffledTracks.Count - 1; i > 0; i--)
        {
            var randomIndex = Random.Range(0, i + 1);

            (shuffledTracks[i], shuffledTracks[randomIndex]) = (shuffledTracks[randomIndex], shuffledTracks[i]);
        }
    }
}
