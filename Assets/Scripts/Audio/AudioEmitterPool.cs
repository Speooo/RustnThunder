using System.Collections.Generic;
using UnityEngine;

public class AudioEmitterPool : MonoBehaviour
{
    [SerializeField] private AudioEmitter emitterPrefab;
    [SerializeField] private int poolSize;

    private readonly Queue<AudioEmitter> pool = new();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateEmitter();
        }
    }

    private void CreateEmitter()
    {
        AudioEmitter emitter = Instantiate(emitterPrefab, transform);
        emitter.AssignPool(this);
        emitter.gameObject.SetActive(false);

        pool.Enqueue(emitter);
    }

    public AudioEmitter Get()
    {
        AudioEmitter emitter = pool.Dequeue();

        emitter.gameObject.SetActive(true);

        return emitter;
    }

    public void Return(AudioEmitter emitter)
    {
        emitter.gameObject.SetActive(false);

        pool.Enqueue(emitter);
    }
}
