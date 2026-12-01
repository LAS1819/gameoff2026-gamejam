using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MasterVolumePref = "SilentFeel.Volume.Master";
    private const string MusicVolumePref = "SilentFeel.Volume.Music";
    private const string SfxVolumePref = "SilentFeel.Volume.SFX";
    private const string AmbientVolumePref = "SilentFeel.Volume.Ambient";

    [SerializeField] private AudioClip themeFatherClip;
    [SerializeField] private AudioClip rememberThemeClip;
    [SerializeField] private AudioClip endingThemeClip;
    [SerializeField] private AudioClip ambulanceAmbientClip;

    private MusicManager musicManager;
    private SFXManager sfxManager;
    private AmbientManager ambientManager;
    private bool roomEventsStarted;
    private bool roomEventsSubscribed;
    private bool realityEventsSubscribed;
    private bool gameEventsSubscribed;
    private bool inventoryEventsSubscribed;
    private bool forestDepthEventsSubscribed;
    private bool rememberThemeUnlocked;
    private float masterVolume = 1f;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private float ambientVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        musicManager = GetComponent<MusicManager>();
        if (musicManager == null)
        {
            musicManager = gameObject.AddComponent<MusicManager>();
        }

        sfxManager = GetComponent<SFXManager>();
        if (sfxManager == null)
        {
            sfxManager = gameObject.AddComponent<SFXManager>();
        }

        ambientManager = GetComponent<AmbientManager>();
        if (ambientManager == null)
        {
            ambientManager = gameObject.AddComponent<AmbientManager>();
        }

        if (themeFatherClip != null)
        {
            musicManager.Configure(themeFatherClip);
        }
        ambientManager.Configure(ambulanceAmbientClip);
        LoadVolumeSettings();
    }

    private void OnEnable()
    {
        TrySubscribeRuntimeEvents();
    }

    private void TrySubscribeRuntimeEvents()
    {
        if (!roomEventsSubscribed && RoomManager.Instance != null)
        {
            RoomManager.Instance.RoomChanged += HandleRoomChanged;
            roomEventsSubscribed = true;
        }

        if (!realityEventsSubscribed && RealityManager.Instance != null)
        {
            RealityManager.Instance.RealityChanged += HandleRealityChanged;
            realityEventsSubscribed = true;
        }

        if (!gameEventsSubscribed && GameManager.Instance != null)
        {
            GameManager.Instance.FlagChanged += HandleFlagChanged;
            gameEventsSubscribed = true;
        }

        if (!inventoryEventsSubscribed && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.ItemAdded += HandleItemAdded;
            inventoryEventsSubscribed = true;
        }

        if (!forestDepthEventsSubscribed && GameManager.Instance != null)
        {
            GameManager.Instance.ForestDepthChanged += HandleForestDepthChanged;
            forestDepthEventsSubscribed = true;
        }
    }

    private void OnDisable()
    {
        if (roomEventsSubscribed && RoomManager.Instance != null)
        {
            RoomManager.Instance.RoomChanged -= HandleRoomChanged;
        }

        if (realityEventsSubscribed && RealityManager.Instance != null)
        {
            RealityManager.Instance.RealityChanged -= HandleRealityChanged;
        }

        if (gameEventsSubscribed && GameManager.Instance != null)
        {
            GameManager.Instance.FlagChanged -= HandleFlagChanged;
        }

        if (inventoryEventsSubscribed && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.ItemAdded -= HandleItemAdded;
        }
        if (forestDepthEventsSubscribed && GameManager.Instance != null)
        {
            GameManager.Instance.ForestDepthChanged -= HandleForestDepthChanged;
        }

        roomEventsSubscribed = false;
        realityEventsSubscribed = false;
        gameEventsSubscribed = false;
        inventoryEventsSubscribed = false;
        forestDepthEventsSubscribed = false;
    }

    private void Start()
    {
        TrySubscribeRuntimeEvents();

        if (musicManager != null)
        {
            musicManager.EnsureTheme();
            var currentReality = RealityManager.Instance != null
                ? RealityManager.Instance.CurrentReality
                : RealityType.Normal;
            musicManager.ApplyReality(currentReality);
        }
        rememberThemeUnlocked = false;
        UpdateAudioContext();
        StartCoroutine(RefreshAudioContextAfterInitialization());
    }

    public void SetThemeClip(AudioClip clip)
    {
        themeFatherClip = clip;
        if (musicManager != null)
        {
            musicManager.Configure(clip);
        }
    }

    public void PlayTheme()
    {
        if (musicManager != null)
        {
            musicManager.EnsureTheme();
        }
    }

    public void StopTheme()
    {
        if (musicManager != null)
        {
            musicManager.Stop();
        }
    }

    public void PlaySFX(SFXCue cue)
    {
        if (sfxManager != null)
        {
            sfxManager.Play(cue);
        }
    }

    public void SetSFXRootVolume(float volume)
    {
        if (sfxManager != null)
        {
            sfxManager.SetRootVolume(volume);
        }
    }

    public float MasterVolume => masterVolume;
    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public float AmbientVolume => ambientVolume;

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        AudioListener.volume = masterVolume;
        PlayerPrefs.SetFloat(MasterVolumePref, masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicManager != null)
        {
            musicManager.SetCategoryVolume(musicVolume);
        }
        PlayerPrefs.SetFloat(MusicVolumePref, musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxManager != null)
        {
            sfxManager.SetCategoryVolume(sfxVolume);
        }
        PlayerPrefs.SetFloat(SfxVolumePref, sfxVolume);
        PlayerPrefs.Save();
    }

    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        if (ambientManager != null)
        {
            ambientManager.SetCategoryVolume(ambientVolume);
        }
        PlayerPrefs.SetFloat(AmbientVolumePref, ambientVolume);
        PlayerPrefs.Save();
    }

    public void ResetVolumeSettings()
    {
        SetMasterVolume(1f);
        SetMusicVolume(1f);
        SetSfxVolume(1f);
        SetAmbientVolume(1f);
    }

    private void LoadVolumeSettings()
    {
        masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumePref, 1f));
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumePref, 1f));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumePref, 1f));
        ambientVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(AmbientVolumePref, 1f));

        AudioListener.volume = masterVolume;
        if (musicManager != null)
        {
            musicManager.SetCategoryVolume(musicVolume);
        }
        if (sfxManager != null)
        {
            sfxManager.SetCategoryVolume(sfxVolume);
        }
        if (ambientManager != null)
        {
            ambientManager.SetCategoryVolume(ambientVolume);
        }
    }

    public void StartSteamLoop()
    {
        if (sfxManager != null)
        {
            sfxManager.StartSteamLoop();
        }
    }

    public void StopSteamLoop()
    {
        if (sfxManager != null)
        {
            sfxManager.StopSteamLoop();
        }
    }

    public void StartMonsterLoop()
    {
        if (sfxManager != null)
        {
            sfxManager.StartMonsterLoop();
        }
    }

    public void StopMonsterLoop()
    {
        if (sfxManager != null)
        {
            sfxManager.StopMonsterLoop();
        }
    }

    private void HandleRoomChanged(RoomData room)
    {
        if (room != null)
        {
            if (room.id == GameManager.MainMenuRoomId)
            {
                rememberThemeUnlocked = false;
            }
            else if (room.id == GameManager.LibraryRoomId)
            {
                rememberThemeUnlocked = true;
            }
        }

        if (roomEventsStarted)
        {
            PlaySFX(SFXCue.RoomTransition);
        }
        roomEventsStarted = true;
        UpdateAudioContext();
    }

    private void HandleRealityChanged(RealityType reality)
    {
        if (musicManager != null)
        {
            musicManager.ApplyReality(reality);
        }

        PlaySFX(SFXCue.Shift);
        UpdateSteamLoop();
        UpdateMonsterLoop();
    }

    private void HandleFlagChanged(string flagName)
    {
        var gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            return;
        }

        if (gameManager.HasFlag(flagName))
        {
            if (flagName == GameFlagNames.DoorOpened
                || flagName == GameFlagNames.LibraryDoorUnlocked
                || flagName == GameFlagNames.BasementUnlocked
                || flagName == GameFlagNames.LibrarySecretDoorOpen
                || flagName == GameFlagNames.BasementDoorVisible)
            {
                PlaySFX(SFXCue.DoorAction);
            }

            if (flagName == GameFlagNames.PressureValveRepaired)
            {
                PlaySFX(SFXCue.PressureValveAction);
            }

            if (flagName == GameFlagNames.BedroomComputerPowered
                || flagName == GameFlagNames.BedroomComputerDiskInserted)
            {
                PlaySFX(SFXCue.ItemUse);
            }

            if (flagName == GameFlagNames.LibraryShelfActivated)
            {
                PlaySFX(SFXCue.ShelfSecretAction);
            }

            if (flagName == GameFlagNames.BedroomLightOn)
            {
                PlaySFX(SFXCue.LightSwitch);
            }

            if (flagName == GameFlagNames.BasementCodeUsed)
            {
                PlaySFX(SFXCue.ItemUse);
            }
        }

        if (flagName == GameFlagNames.SteamEnabled)
        {
            UpdateSteamLoop();
        }
        UpdateMonsterLoop();
    }

    private void HandleItemAdded(InventoryItemData _)
    {
        PlaySFX(SFXCue.ItemPickup);
    }

    private void HandleForestDepthChanged(int _)
    {
        UpdateMusic();
        UpdateForestAmbient();
    }

    private void UpdateSteamLoop()
    {
        var gameManager = GameManager.Instance;
        var realityManager = RealityManager.Instance;
        var roomManager = RoomManager.Instance;
        var shouldPlay = gameManager != null
            && realityManager != null
            && roomManager != null
            && roomManager.CurrentRoom != null
            && roomManager.CurrentRoom.id == GameManager.BasementRoomId
            && realityManager.CurrentReality == RealityType.OtherSide
            && gameManager.HasFlag(GameFlagNames.SteamEnabled);

        if (shouldPlay)
        {
            StartSteamLoop();
        }
        else
        {
            StopSteamLoop();
        }
    }

    private void UpdateMonsterLoop()
    {
        var roomManager = RoomManager.Instance;
        var shouldPlay = false;

        if (roomManager != null && roomManager.CurrentRoom != null)
        {
            foreach (var interactable in roomManager.CurrentRoom.interactables)
            {
                if (interactable == null
                    || (!interactable.id.Equals("wardrobe_monster", System.StringComparison.OrdinalIgnoreCase)
                        && !interactable.id.Equals("denial_manifestation", System.StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                if (roomManager.IsInteractableVisible(interactable))
                {
                    shouldPlay = true;
                    break;
                }
            }
        }

        if (shouldPlay)
        {
            StartMonsterLoop();
        }
        else
        {
            StopMonsterLoop();
        }
    }

    private void UpdateForestAmbient()
    {
        var roomManager = RoomManager.Instance;
        var gameManager = GameManager.Instance;
        var shouldPlay = ambientManager != null
            && roomManager != null
            && roomManager.CurrentRoom != null
            && roomManager.CurrentRoom.id == GameManager.ForestRoomId
            && gameManager != null
            && gameManager.ForestDepthLevel < 6;

        if (shouldPlay)
        {
            ambientManager.StartAmbient();
        }
        else
        {
            ambientManager.StopAmbient();
        }
    }

    private void UpdateMusic()
    {
        if (musicManager == null)
        {
            return;
        }

        var room = RoomManager.Instance != null
            ? RoomManager.Instance.CurrentRoom
            : null;
        var clip = themeFatherClip;

        if (room != null)
        {
            if (room.id == GameManager.MainMenuRoomId)
            {
                clip = endingThemeClip;
            }
            else if (room.id == GameManager.ForestRoomId
                && GameManager.Instance != null
                && GameManager.Instance.ForestDepthLevel >= 6)
            {
                clip = endingThemeClip;
            }
            else if (rememberThemeUnlocked)
            {
                clip = rememberThemeClip;
            }
        }

        var currentReality = RealityManager.Instance != null
            ? RealityManager.Instance.CurrentReality
            : RealityType.Normal;

        musicManager.PlayTrack(clip, currentReality);
        musicManager.ApplyReality(currentReality);
    }

    private void UpdateAudioContext()
    {
        UpdateMusic();
        UpdateSteamLoop();
        UpdateMonsterLoop();
        UpdateForestAmbient();
    }

    private IEnumerator RefreshAudioContextAfterInitialization()
    {
        yield return new WaitForEndOfFrame();
        UpdateAudioContext();
    }
}
