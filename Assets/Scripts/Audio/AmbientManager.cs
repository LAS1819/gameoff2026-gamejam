using UnityEngine;
using UnityEngine.Audio;

public class AmbientManager : MonoBehaviour
{
    [SerializeField] private AudioMixer mainAudioMixer;
    [SerializeField] private string ambientGroupName = "Ambient";
    [SerializeField] private AudioMixerGroup ambientOutputGroup;
    [SerializeField, Range(0f, 1f)] private float volume = 0.55f;

    private AudioSource ambientSource;
    private AudioClip ambientClip;
    private float categoryVolume = 1f;

    private void Awake()
    {
        EnsureSource();
    }

    public void Configure(AudioClip clip)
    {
        ambientClip = clip;
        EnsureSource();
        if (ambientSource.clip != ambientClip)
        {
            ambientSource.clip = ambientClip;
        }
    }

    public void StartAmbient()
    {
        EnsureSource();
        if (ambientClip == null)
        {
            Debug.LogWarning("[AmbientManager] No ambient clip assigned.");
            return;
        }

        ambientSource.loop = true;
        ambientSource.volume = volume * categoryVolume;
        if (!ambientSource.isPlaying)
        {
            ambientSource.Play();
        }
    }

    public void StopAmbient()
    {
        if (ambientSource != null && ambientSource.isPlaying)
        {
            ambientSource.Stop();
        }
    }

    public void SetCategoryVolume(float volume)
    {
        categoryVolume = Mathf.Clamp01(volume);
        if (ambientSource != null && ambientSource.isPlaying)
        {
            ambientSource.volume = this.volume * categoryVolume;
        }
    }

    private void EnsureSource()
    {
        if (ambientSource == null)
        {
            foreach (var source in GetComponentsInChildren<AudioSource>(true))
            {
                if (source.gameObject.name == "Ambient Loop")
                {
                    ambientSource = source;
                    break;
                }
            }
            if (ambientSource == null)
            {
                var sourceObject = new GameObject("Ambient Loop");
                sourceObject.transform.SetParent(transform);
                sourceObject.transform.localPosition = Vector3.zero;
                ambientSource = sourceObject.AddComponent<AudioSource>();
            }
        }

        ResolveOutputGroup();
        ambientSource.outputAudioMixerGroup = ambientOutputGroup;
        ambientSource.spatialBlend = 0f;
        ambientSource.playOnAwake = false;
    }

    private void ResolveOutputGroup()
    {
        if (ambientOutputGroup != null)
        {
            return;
        }

        if (mainAudioMixer == null)
        {
            mainAudioMixer = Resources.Load<AudioMixer>("MainAudioMixer");
        }

        if (mainAudioMixer == null)
        {
#if UNITY_EDITOR
            mainAudioMixer = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/Audio/MainAudioMixer.mixer");
#else
            return;
#endif
        }

        var groups = mainAudioMixer.FindMatchingGroups(ambientGroupName);
        if (groups != null && groups.Length > 0)
        {
            ambientOutputGroup = groups[0];
        }
    }
}
