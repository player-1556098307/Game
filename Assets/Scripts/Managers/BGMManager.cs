using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BGMManager : Singleton<BGMManager>
{
    public AudioSource audioSource;
    public AudioClip normalBGM;
    public AudioClip chaseBGM;

    [Header("Fade Settings")]
    public float fadeDuration = 1.0f;

    private Coroutine currentFadeCoroutine;
    private HashSet<object> chaseRequesters = new HashSet<object>();
    private AudioClip targetClip;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        targetClip = normalBGM;
        audioSource.clip = normalBGM;
        audioSource.volume = 0.1f;
        audioSource.Play();
    }

    public void RequestChaseBGM(object requester)
    {
        chaseRequesters.Add(requester);
        UpdateBGM();
    }

    public void ReleaseChaseBGM(object requester)
    {
        chaseRequesters.Remove(requester);
        UpdateBGM();
    }

    private void UpdateBGM()
    {
        var newClip = chaseRequesters.Count > 0 ? chaseBGM : normalBGM;

        if (newClip == targetClip || currentFadeCoroutine != null)
            return;

        targetClip = newClip;

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }
        currentFadeCoroutine = StartCoroutine(FadeOutAndSwitchBGM(targetClip));
    }

    private IEnumerator FadeOutAndSwitchBGM(AudioClip newClip)
    {
        float startVolume = audioSource.volume;

        // 淡出当前音乐
        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = newClip;
        audioSource.Play();

        // 淡入新音乐
        while (audioSource.volume < startVolume)
        {
            audioSource.volume += startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        currentFadeCoroutine = null;
    }
}