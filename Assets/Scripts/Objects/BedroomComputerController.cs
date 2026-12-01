using System;
using UnityEngine;

public class BedroomComputerController : MonoBehaviour
{
    private const string FloppyDiskItemId = "floppy_disk";
    private const string BasementCodeItemId = "basement_code";
    private const string BasementCodeAliasItemId = "code_basement";

    [SerializeField] private SpriteStateController powerStateController;

    public bool IsPowered { get; private set; }
    public bool HasFloppyInserted { get; private set; }

    private void Awake()
    {
        if (powerStateController == null)
        {
            powerStateController = GetComponentInChildren<SpriteStateController>(true);
        }

        var poweredFlag = GameManager.Instance != null && GameManager.Instance.HasFlag(GameFlagNames.BedroomComputerPowered);
        var floppyFlag = GameManager.Instance != null && GameManager.Instance.HasFlag(GameFlagNames.BedroomComputerDiskInserted);

        SetPowered(poweredFlag);
        SetDiskInserted(floppyFlag);
    }

    public void TogglePower()
    {
        SetPowered(!IsPowered);
        var message = IsPowered
            ? "The tower clicks awake. The monitor hums as if it remembers what it was left to say."
            : "The tower powers down. The monitor keeps a faint memory of light before going dark.";

        ShowFeedback(message, 1.4f);
    }

    public bool TryInsertFloppyDisk()
    {
        var inventory = InventoryManager.Instance;
        if (inventory == null)
        {
            return false;
        }

        if (!IsPowered)
        {
            ShowFeedback("The disk needs the machine awake before I can insert it.", 1.6f);
            if (!string.IsNullOrEmpty(inventory.SelectedItemId))
            {
                inventory.DeselectSelectedItem();
            }

            return false;
        }

        if (!inventory.HasItem(FloppyDiskItemId))
        {
            ShowFeedback("The drive is empty, but I still do not have the disk it needs.", 1.6f);
            return false;
        }

        if (!string.Equals(inventory.SelectedItemId, FloppyDiskItemId, StringComparison.OrdinalIgnoreCase))
        {
            ShowFeedback("I need to select the floppy disk before the drive can read it.", 1.6f);
            return false;
        }

        inventory.RemoveItem(FloppyDiskItemId);
        SetDiskInserted(true);
        AwardBasementCode();

        ShowFeedback("The disk settles into the drive. The screen wakes and a Basement code appears.", 2.2f);
        return true;
    }

    public bool TryReadMonitor()
    {
        if (!IsPowered)
        {
            ShowFeedback("The monitor is dark. The tower needs power first.", 1.6f);
            return true;
        }

        if (!HasFloppyInserted)
        {
            ShowFeedback("The screen waits for the disk as patiently as an unfinished message.", 1.6f);
            return true;
        }

        var codeText = "Basement access code: 1958";
        AwardBasementCode();

        ShowFeedback($"The monitor holds a message for me: {codeText}.", 2.6f);
        return true;
    }

    public void SetPowered(bool powered)
    {
        IsPowered = powered;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetFlag(GameFlagNames.BedroomComputerPowered, powered);
        }

        RefreshVisualState();
    }

    public void SetDiskInserted(bool inserted)
    {
        HasFloppyInserted = inserted;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetFlag(GameFlagNames.BedroomComputerDiskInserted, inserted);
        }

        if (!inserted && GameManager.Instance != null)
        {
            GameManager.Instance.SetFlag(GameFlagNames.BasementCodeAcquired, false);
        }
    }

    private void RefreshVisualState()
    {
        if (powerStateController == null)
        {
            return;
        }

        powerStateController.SetState(IsPowered ? 1 : 0);
    }

    private void AwardBasementCode()
    {
        var inventoryManager = InventoryManager.Instance;
        if (inventoryManager == null)
        {
            return;
        }

        var hasCode = inventoryManager.HasItem(BasementCodeItemId)
            || inventoryManager.HasItem(BasementCodeAliasItemId);
        if (!hasCode)
        {
            inventoryManager.AddItem(InteractionItemFactory.CreateBasementCode());
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetFlag(GameFlagNames.BasementCodeAcquired, true);
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.RefreshInventoryUI();
        }
    }

    private static void ShowFeedback(string message, float duration)
    {
        var uiManager = UIManager.Instance;
        if (uiManager != null)
        {
            uiManager.ShowFeedback(message, duration);
        }
    }
}
