using UnityEngine;
using System.Collections.Generic;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource pushSource;

    [Header("Audio Clips")]
    [SerializeField] private List<AudioData> sfxClips;
    [SerializeField] private List<AudioData> bgmClips;
    [SerializeField] private AudioData pushClip; 

    private Dictionary<string, AudioData> sfxDict = new();
    private Dictionary<string, AudioData> bgmDict = new();

    private void Awake()
    {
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
            pushSource.volume = pushClip.volume;
        }
    }

    private void Start()
    {
        AudioController.Instance.PlayBGM("Background");
    }

    public void PlaySFX(string id)
    {
        if (!sfxDict.TryGetValue(id, out AudioData data) || data.clips.Length == 0)
        {
            Debug.LogWarning($"SFX '{id}' not found or empty.");
            return;
        }

        AudioClip clip = data.clips[Random.Range(0, data.clips.Length)];
        sfxSource.pitch = Random.Range(data.pitchRange.x, data.pitchRange.y);
        sfxSource.PlayOneShot(clip, data.volume);
    }

    public void PlayBGM(string id)
    {
        if (!bgmDict.TryGetValue(id, out AudioData data) || data.clips.Length == 0)
        {
            Debug.LogWarning($"BGM '{id}' not found or empty.");
            return;
        }

        AudioClip clip = data.clips[0];
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = data.volume;

        StartCoroutine(CrossfadeBGM());
    }

    private System.Collections.IEnumerator CrossfadeBGM(float fadeTime = 1f)
    {
        float startVol = 0f;
        bgmSource.volume = 0f;
        bgmSource.Play();

        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVol, 1f, t / fadeTime);
            yield return null;
        }

        bgmSource.volume = 1f;
    }

    public void PlayPush()
    {
        Debug.Log("Play push");
        if (pushSource != null)
            pushSource.Play();
    }

    public void StopPush()
    {
        Debug.Log("Stopp push");
        if (pushSource != null && pushSource.isPlaying)
            pushSource.Stop();
    }
}
