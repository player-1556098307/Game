using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAudioPlayer : MonoBehaviour
{
    private Coroutine returnAudioCoroutine;

    public void PlaySound(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {

        if (clip == null || AudioPoolManager.Instance == null)
        {
            return;
        }

        AudioSource audioSource = AudioPoolManager.Instance.GetAudioSource();
        if (audioSource == null) return; 
        audioSource.transform.position = transform.position;
        audioSource.clip = clip;
        audioSource.volume = volumeScale;
        audioSource.pitch = pitch;
        audioSource.Play();

        // 启动协程在音效播放完毕后回收AudioSource
        if (returnAudioCoroutine != null)
        {
            StopCoroutine(returnAudioCoroutine);
        }
        returnAudioCoroutine = StartCoroutine(ReturnAudioSourceAfterPlay(audioSource));
    }

    private IEnumerator ReturnAudioSourceAfterPlay(AudioSource source)
    {
        if (source == null) yield break;

        yield return new WaitWhile(() => source.isPlaying);
        if (source != null && AudioPoolManager.Instance != null)
        {
            AudioPoolManager.Instance.ReturnAudioSource(source);
        }
        returnAudioCoroutine = null;
    }
}
