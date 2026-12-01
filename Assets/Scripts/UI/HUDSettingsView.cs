using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class HUDSettingsView
{
    private readonly HUDController hud;
    private VisualElement overlay;
    private VisualElement panel;
    private Label masterValue;
    private Label musicValue;
    private Label sfxValue;
    private Label ambientValue;
    private Button closeButton;

    public bool IsVisible
    {
        get
        {
            return overlay != null && overlay.ClassListContains("visible");
        }
    }

    public HUDSettingsView(HUDController hud, VisualElement root)
    {
        this.hud = hud;
        Build(root);
        RefreshValues();
    }

    public void Update()
    {
        if (!IsVisible)
        {
            return;
        }

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Hide();
        }
    }

    public void Show()
    {
        if (overlay == null)
        {
            return;
        }

        RefreshValues();
        hud.SetGameplayControlsVisible(false);
        overlay.style.display = DisplayStyle.Flex;
        overlay.AddToClassList("visible");
        hud.MarkModalInputConsumed();
        closeButton.Focus();
    }

    public void Hide()
    {
        if (overlay != null)
        {
            overlay.RemoveFromClassList("visible");
            overlay.style.display = DisplayStyle.None;
        }
        hud.MarkModalInputConsumed();
        hud.SetGameplayControlsVisible(true);
    }

    private void Build(VisualElement root)
    {
        if (root == null)
        {
            return;
        }

        overlay = root.Q<VisualElement>("settings-overlay");
        if (overlay == null)
        {
            overlay = new VisualElement { name = "settings-overlay" };
            overlay.AddToClassList("settings-overlay");
            root.Add(overlay);
        }

        overlay.pickingMode = PickingMode.Position;
        overlay.style.display = DisplayStyle.None;

        var backdrop = overlay.Q<VisualElement>("settings-backdrop");
        if (backdrop == null)
        {
            backdrop = new VisualElement { name = "settings-backdrop" };
            backdrop.AddToClassList("settings-backdrop");
            backdrop.pickingMode = PickingMode.Ignore;
            overlay.Add(backdrop);
        }

        panel = overlay.Q<VisualElement>("settings-panel");
        if (panel == null)
        {
            panel = new VisualElement { name = "settings-panel" };
            panel.AddToClassList("settings-panel");
            overlay.Add(panel);
        }

        AddLabel(panel, "settings-eyebrow", "AUDIO");
        AddLabel(panel, "settings-title", "Settings");

        masterValue = AddVolumeRow(panel, "General", "settings-master-value", ChangeMasterVolume);
        musicValue = AddVolumeRow(panel, "Music", "settings-music-value", ChangeMusicVolume);
        sfxValue = AddVolumeRow(panel, "SFX", "settings-sfx-value", ChangeSfxVolume);
        ambientValue = AddVolumeRow(panel, "Ambience", "settings-ambient-value", ChangeAmbientVolume);

        var actions = new VisualElement { name = "settings-actions" };
        actions.AddToClassList("settings-actions");
        panel.Add(actions);

        var resetButton = new Button { name = "settings-reset", text = "Reset" };
        resetButton.AddToClassList("settings-action-button");
        resetButton.clicked += ResetVolumeSettings;
        actions.Add(resetButton);

        closeButton = new Button { name = "settings-close", text = "Close" };
        closeButton.AddToClassList("settings-action-button");
        closeButton.clicked += Hide;
        actions.Add(closeButton);
    }

    private static void AddLabel(VisualElement parent, string name, string text)
    {
        var label = new Label { name = name, text = text };
        label.AddToClassList(name);
        parent.Add(label);
    }

    private Label AddVolumeRow(
        VisualElement parent,
        string labelText,
        string valueName,
        System.Action<float> changeVolume)
    {
        var row = new VisualElement { name = valueName + "-row" };
        row.AddToClassList("settings-volume-row");
        parent.Add(row);

        var label = new Label { name = valueName + "-label", text = labelText };
        label.AddToClassList("settings-volume-label");
        row.Add(label);

        var controls = new VisualElement { name = valueName + "-controls" };
        controls.AddToClassList("settings-volume-controls");
        row.Add(controls);

        var minus = new Button { name = valueName + "-minus", text = "-" };
        minus.AddToClassList("settings-volume-button");
        minus.clicked += () => changeVolume(-0.1f);
        controls.Add(minus);

        var value = new Label { name = valueName, text = "100%" };
        value.AddToClassList("settings-volume-value");
        controls.Add(value);

        var plus = new Button { name = valueName + "-plus", text = "+" };
        plus.AddToClassList("settings-volume-button");
        plus.clicked += () => changeVolume(0.1f);
        controls.Add(plus);
        return value;
    }

    private void ChangeMasterVolume(float amount)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(AudioManager.Instance.MasterVolume + amount);
        }
        RefreshValues();
    }

    private void ChangeMusicVolume(float amount)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(AudioManager.Instance.MusicVolume + amount);
        }
        RefreshValues();
    }

    private void ChangeSfxVolume(float amount)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(AudioManager.Instance.SfxVolume + amount);
            AudioManager.Instance.PlaySFX(SFXCue.UiClick);
        }
        RefreshValues();
    }

    private void ChangeAmbientVolume(float amount)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetAmbientVolume(AudioManager.Instance.AmbientVolume + amount);
        }
        RefreshValues();
    }

    private void ResetVolumeSettings()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetVolumeSettings();
        }
        RefreshValues();
    }

    private void RefreshValues()
    {
        if (AudioManager.Instance == null)
        {
            return;
        }

        masterValue.text = FormatVolume(AudioManager.Instance.MasterVolume);
        musicValue.text = FormatVolume(AudioManager.Instance.MusicVolume);
        sfxValue.text = FormatVolume(AudioManager.Instance.SfxVolume);
        ambientValue.text = FormatVolume(AudioManager.Instance.AmbientVolume);
    }

    private static string FormatVolume(float volume)
    {
        return Mathf.RoundToInt(Mathf.Clamp01(volume) * 100f) + "%";
    }
}
