using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioMixer mainAudioMixer;
    [SerializeField] private string musicGroupName = "Music";
    [SerializeField] private AudioClip themeFatherClip;
    [SerializeField] private AudioMixerGroup musicOutputGroup;
    [SerializeField] private bool loop = true;
    [SerializeField, Range(0f, 1f)] private float normalVolume = 0.80f;
    [SerializeField, Range(0.8f, 1.2f)] private float normalPitch = 1f;
    [SerializeField, Range(0.8f, 1.2f)] private float otherSidePitch = 1.08f;
    [SerializeField, Range(0f, 1f)] private float otherSideVolume = 0.90f;
    [SerializeField, Range(0f, 2f)] private float trackFadeDuration = 0.35f;

    private AudioSource musicSource;
    private Coroutine trackRoutine;
    private RealityType currentReality = RealityType.Normal;
    private float categoryVolume = 1f;

    private void Awake()
    {
        EnsureSource();
    }

    private void Start()
    {
        EnsureTheme();
    }

    public void Configure(AudioClip clip)
    {
        themeFatherClip = clip;
        EnsureSource();
        ApplyClip();
    }

    public void PlayTrack(AudioClip clip, RealityType reality)
    {
        if (clip == null)
        {
            return;
        }

        currentReality = ResolveReality(reality);
        EnsureSource();
        if (musicSource.clip == clip)
        {
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
            ApplyReality(currentReality);
            return;
        }

        if (trackRoutine != null)
        {
            StopCoroutine(trackRoutine);
        }
        trackRoutine = StartCoroutine(SwitchTrackRoutine(clip));
    }

    public void EnsureTheme()
    {
        EnsureSource();

        if (themeFatherClip == null)
        {
            Debug.LogWarning("[MusicManager] No theme clip assigned in the Inspector.");
            return;
        }

        if (musicSource.clip != themeFatherClip)
        {
            musicSource.clip = themeFatherClip;
        }

        musicSource.loop = loop;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;

        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
        ApplyReality(currentReality);
    }

    public void ApplyReality(RealityType reality)
    {
        EnsureSource();

        if (musicSource == null || musicSource.clip == null)
        {
            return;
        }

        currentReality = ResolveReality(reality);
        var isOtherSide = currentReality == RealityType.OtherSide;
        musicSource.pitch = isOtherSide ? otherSidePitch : normalPitch;
        var targetVolume = isOtherSide ? otherSideVolume : normalVolume;
        musicSource.volume = targetVolume * categoryVolume;
    }

    public void SetCategoryVolume(float volume)
    {
        categoryVolume = Mathf.Clamp01(volume);
        ApplyReality(currentReality);
    }

    public void Stop()
    {
        if (trackRoutine != null)
        {
            StopCoroutine(trackRoutine);
            trackRoutine = null;
        }
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    private void EnsureSource()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        ResolveOutputGroup();

        if (musicOutputGroup != null)
        {
            musicSource.outputAudioMixerGroup = musicOutputGroup;
        }
    }

    private void ResolveOutputGroup()
    {
        if (musicOutputGroup != null)
        {
            return;
        }

        if (mainAudioMixer == null)
        {
            mainAudioMixer = LoadMainMixer();
        }

        if (mainAudioMixer == null)
        {
            return;
        }

        var groups = mainAudioMixer.FindMatchingGroups(musicGroupName);
        if (groups != null && groups.Length > 0)
        {
            musicOutputGroup = groups[0];
        }
    }

    private static AudioMixer LoadMainMixer()
    {
        var mixer = Resources.Load<AudioMixer>("MainAudioMixer");
        if (mixer != null)
        {
            return mixer;
        }

#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/Audio/MainAudioMixer.mixer");
#else
        return null;
#endif
    }

    private void ApplyClip()
    {
        if (themeFatherClip == null)
        {
            return;
        }

        if (musicSource.clip != themeFatherClip)
        {
            musicSource.clip = themeFatherClip;
        }

        ResolveOutputGroup();
        musicSource.loop = loop;
        musicSource.outputAudioMixerGroup = musicOutputGroup;
        musicSource.volume = normalVolume * categoryVolume;
    }

    private IEnumerator SwitchTrackRoutine(AudioClip clip)
    {
        var startVolume = musicSource.volume;

        if (musicSource.isPlaying && trackFadeDuration > 0f)
        {
            var elapsed = 0f;
            while (elapsed < trackFadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / trackFadeDuration);
                yield return null;
            }
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.pitch = currentReality == RealityType.OtherSide ? otherSidePitch : normalPitch;
        musicSource.loop = loop;
        musicSource.Play();

        if (trackFadeDuration > 0f)
        {
            var elapsed = 0f;
            while (elapsed < trackFadeDuration)
            {
                elapsed += Time.deltaTime;
                var frameTargetVolume = currentReality == RealityType.OtherSide ? otherSideVolume : normalVolume;
                musicSource.volume = Mathf.Lerp(0f, frameTargetVolume * categoryVolume, elapsed / trackFadeDuration);
                yield return null;
            }
        }

        ApplyReality(currentReality);
        trackRoutine = null;
    }

    private static RealityType ResolveReality(RealityType fallbackReality)
    {
        if (RealityManager.Instance == null)
        {
            return fallbackReality;
        }

        return RealityManager.Instance.CurrentReality;
    }

}
