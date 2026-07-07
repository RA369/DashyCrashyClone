using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioUtils : MonoBehaviour
{
    public static AudioUtils Instance;

    [Header("Audio Source Pool")]
    [SerializeField] private AudioSource sourcePrefab;
    [SerializeField] private int poolSize = 10;

    private readonly Queue<AudioSource> pool = new();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            AudioSource s = Instantiate(sourcePrefab, transform);
            s.playOnAwake = false;
            s.gameObject.SetActive(false);
            pool.Enqueue(s);
        }
    }

    //-------------------------------------------------------
    // GET SOURCE
    //-------------------------------------------------------

    private AudioSource GetSource()
    {
        AudioSource source;

        if (pool.Count > 0)
        {
            source = pool.Dequeue();
        }
        else
        {
            source = Instantiate(sourcePrefab, transform);
        }

        source.gameObject.SetActive(true);

        return source;
    }

    private IEnumerator Return(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);

        source.gameObject.SetActive(false);
        pool.Enqueue(source);
    }

    //-------------------------------------------------------
    // PLAY
    //-------------------------------------------------------

    public void Play(AudioClip clip, float volume = 1f)
    {
        AudioSource s = GetSource();

        s.pitch = 1;
        s.volume = volume;
        s.clip = clip;

        s.Play();

        StartCoroutine(Return(s));
    }

    //-------------------------------------------------------
    // RANDOM PITCH
    //-------------------------------------------------------

    public void PlayRandomPitch(
        AudioClip clip,
        float minPitch = .9f,
        float maxPitch = 1.1f,
        float volume = 1)
    {
        AudioSource s = GetSource();

        s.pitch = Random.Range(minPitch, maxPitch);
        s.volume = volume;
        s.clip = clip;

        s.Play();

        StartCoroutine(Return(s));
    }

    //-------------------------------------------------------
    // RANDOM CLIP
    //-------------------------------------------------------

    public void PlayRandom(AudioClip[] clips)
    {
        if (clips.Length == 0)
            return;

        Play(clips[Random.Range(0, clips.Length)]);
    }

    //-------------------------------------------------------
    // RANDOM CLIP + RANDOM PITCH
    //-------------------------------------------------------

    public void PlayRandom(
        AudioClip[] clips,
        float minPitch,
        float maxPitch)
    {
        if (clips.Length == 0)
            return;

        PlayRandomPitch(
            clips[Random.Range(0, clips.Length)],
            minPitch,
            maxPitch);
    }

    //-------------------------------------------------------
    // LAYERED SOUND
    //-------------------------------------------------------

    public void PlayLayered(params AudioClip[] clips)
    {
        foreach (AudioClip clip in clips)
            Play(clip);
    }

    //-------------------------------------------------------
    // VOLUME FADE
    //-------------------------------------------------------

    public void FadeVolume(
        AudioSource source,
        float target,
        float duration)
    {
        LeanTween.value(
            source.gameObject,
            source.volume,
            target,
            duration)
            .setOnUpdate(v =>
            {
                source.volume = v;
            });
    }

    //-------------------------------------------------------
    // PITCH FADE
    //-------------------------------------------------------

    public void FadePitch(
        AudioSource source,
        float target,
        float duration)
    {
        LeanTween.value(
            source.gameObject,
            source.pitch,
            target,
            duration)
            .setOnUpdate(v =>
            {
                source.pitch = v;
            });
    }

    //-------------------------------------------------------
    // STOP
    //-------------------------------------------------------

    public void Stop(AudioSource source)
    {
        source.Stop();
    }

    //-------------------------------------------------------
    // STOP ALL
    //-------------------------------------------------------

    public void StopAll()
    {
        foreach (AudioSource s in GetComponentsInChildren<AudioSource>())
        {
            s.Stop();
        }
    }
}