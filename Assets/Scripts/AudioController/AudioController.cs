using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource pushSource;

    [Header("Volume Settings (0–1)")]
    public float SFXVolume = 1f;        // Controlled by slider
    public float MusicVolume = 0.35f;   // Controlled by slider

    [Header("Audio Clips")]
    [SerializeField] private List<AudioData> sfxClips;
    [SerializeField] private List<AudioData> bgmClips;
    [SerializeField] private AudioData pushClip;

    private Dictionary<string, AudioData> sfxDict = new();
    private Dictionary<string, AudioData> bgmDict = new();

    private void Awake()
    {
        PlayerPrefs.DeleteAll();
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var sfx in sfxClips)
            sfxDict[sfx.id] = sfx;

        foreach (var bgm in bgmClips)
            bgmDict[bgm.id] = bgm;

        if (pushClip != null && pushClip.clips.Length > 0)
        {
            pushSource.clip = pushClip.clips[0];
        }

        // Apply initial volumes
        ApplyVolume();
    }

    private void Start()
    {
        PlayBGM("Background");
    }

    // -------------------------------------------------------
    // APPLY GLOBAL VOLUME LOGIC
    // -------------------------------------------------------
    public void ApplyVolume()
    {
        if (sfxSource != null)
            sfxSource.volume = SFXVolume;

        if (pushSource != null)
            pushSource.volume = SFXVolume;

        if (bgmSource != null)
            bgmSource.volume = MusicVolume;
    }

    // Called by slider
    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        ApplyVolume();
    }

    // Called by slider
    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        ApplyVolume();
    }

    // -------------------------------------------------------
    // SFX
    // -------------------------------------------------------
    public void PlaySFX(string id)
    {
        if (!sfxDict.TryGetValue(id, out AudioData data) || data.clips.Length == 0)
            return;

        AudioClip clip = data.clips[Random.Range(0, data.clips.Length)];

        // Apply pitch only — volume controlled globally
        sfxSource.pitch = Random.Range(data.pitchRange.x, data.pitchRange.y);

        sfxSource.PlayOneShot(clip, SFXVolume);
    }

    // -------------------------------------------------------
    // BGM
    // -------------------------------------------------------
    public void PlayBGM(string id)
    {
        if (!bgmDict.TryGetValue(id, out AudioData data) || data.clips.Length == 0)
            return;

        bgmSource.clip = data.clips[0];
        bgmSource.loop = true;
        bgmSource.volume = 0f;
        bgmSource.Play();

        StartCoroutine(FadeInBGM());
    }

    private IEnumerator FadeInBGM(float fadeTime = 1f)
    {
        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, MusicVolume, t / fadeTime);
            yield return null;
        }

        bgmSource.volume = MusicVolume;
    }

    // -------------------------------------------------------
    public void PlayPush() => pushSource?.Play();
    public void StopPush()
    {
        if (pushSource != null && pushSource.isPlaying)
            pushSource.Stop();
    }
}
