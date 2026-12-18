using System;
using System.Collections;
using UnityEngine;

public class DoctorNarrator : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip introClip;
    public float delayBeforeSpeech = 0.8f;
    public float testDuration = 1.5f;

    public event Action OnNarrationCompleted;

    public bool IsPlaying { get; private set; }

    private Coroutine _routine;

    public void PlayIntro()
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(PlayRoutine());
    }

    public void Stop()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
        if (audioSource != null) audioSource.Stop();
        IsPlaying = false;
    }

    private IEnumerator PlayRoutine()
    {
        IsPlaying = true;
        yield return new WaitForSeconds(delayBeforeSpeech);
        if (introClip != null && audioSource != null)
        {
            audioSource.clip = introClip;
            audioSource.Play();

            float startWait = 0f;
            while (startWait < 0.25f && !audioSource.isPlaying)
            {
                startWait += Time.unscaledDeltaTime;
                yield return null;
            }

            if (audioSource.isPlaying)
            {
                while (audioSource.isPlaying) yield return null;
            }
            else
            {
                yield return new WaitForSeconds(testDuration);
            }
        }
        else
        {
            yield return new WaitForSeconds(testDuration);
        }
        IsPlaying = false;
        _routine = null;
        OnNarrationCompleted?.Invoke();
    }
}
