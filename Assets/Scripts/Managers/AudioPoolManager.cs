using UnityEngine;
using System.Collections.Generic;


public class AudioPoolManager : Singleton<AudioPoolManager>
{
    [Header("Settings")]
    public int initialPoolSize = 10;

    public GameObject audioSourcePrefab;

    private Queue<AudioSource> audioSourcePool = new Queue<AudioSource>();

    protected override void Awake()
    {
        base.Awake();
        audioSourcePrefab = Resources.Load<GameObject>("Prefabs/AudioSourcePrefab");
        DontDestroyOnLoad(this);
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateNewAudioSource();
        }
    }

    private AudioSource CreateNewAudioSource()
    {
        if (audioSourcePrefab == null) 
        {
            return null;
        }

        GameObject audioObj = Instantiate(audioSourcePrefab, transform);
        if (audioObj == null) return null;

        AudioSource audioSource = audioObj.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Destroy(audioObj);
            return null;
        }

        audioSourcePool.Enqueue(audioSource);
        return audioSource;
    }

    public AudioSource GetAudioSource()
    {
        if (audioSourcePool.Count == 0)
        {
            // 如果池空了，创建新的AudioSource
            AudioSource newSource = CreateNewAudioSource();

            if (newSource == null) return null;
        }

        AudioSource source = audioSourcePool.Dequeue();
        if (source != null)
        {
            source.gameObject.SetActive(true);
        }
        return source;
    }

    public void ReturnAudioSource(AudioSource source)
    {
        source.Stop();
        source.clip = null;
        source.gameObject.SetActive(false);
        audioSourcePool.Enqueue(source);
    }
}