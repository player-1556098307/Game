using UnityEngine;
using System.Collections;

public class EnemyAudioPlayer : MonoBehaviour
{
    private FSM fsm;
    private float footstepTimer;
    private Coroutine returnAudioCoroutine;

    private void Awake()
    {
        fsm = GetComponent<FSM>();
    }

    private void Update()
    {
        PlayMovementSounds();
    }

    private void PlayMovementSounds()
    {
        if (fsm.currentState == fsm.states[StateType.Patrol] ||
            fsm.currentState == fsm.states[StateType.Chase])
        {
            footstepTimer += Time.deltaTime;
            if (footstepTimer >= fsm.parameter.footstepInterval)
            {
                footstepTimer = 0;
                PlaySound(fsm.parameter.footstepSound);
            }
        }
    }

    public void PlaySound(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {

        if (clip == null || AudioPoolManager.Instance == null)
        {
            return;
        } 

        AudioSource audioSource = AudioPoolManager.Instance.GetAudioSource();
        if (audioSource == null)
        {
            return;
        }
        audioSource.transform.position = transform.position;
        audioSource.clip = clip;
        audioSource.volume = fsm.parameter.audioVolume * volumeScale;
        audioSource.pitch = pitch;
        audioSource.Play();

        // 启动协程在音效播放完毕后回收AudioSource
        if (returnAudioCoroutine != null)
        {
            StopCoroutine(returnAudioCoroutine);
        }
        returnAudioCoroutine = StartCoroutine(ReturnAudioSourceAfterPlay(audioSource));
    }

    public void PlaySoundRandomPitch(AudioClip clip, float minPitch = 0.9f, float maxPitch = 1.1f)
    {


        float randomPitch = Random.Range(minPitch, maxPitch);
        PlaySound(clip, 1f, randomPitch);
    }

    private IEnumerator ReturnAudioSourceAfterPlay(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);
        AudioPoolManager.Instance.ReturnAudioSource(source);
        returnAudioCoroutine = null;
    }

}