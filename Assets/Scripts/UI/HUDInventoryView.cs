using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class HUDInventoryView
{
    private readonly Action<string, float> showFeedback;
    private readonly Dictionary<string, Sprite> itemIconsById = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<VisualElement> slots = new();
    private VisualElement inventoryPanel;

    public HUDInventoryView(MonoBehaviour owner, VisualElement root, Action<string, float> showFeedback)
    {
        this.showFeedback = showFeedback;
        inventoryPanel = root.Q<VisualElement>("inventory-panel");
        slots.Clear();
        slots.Add(root.Q<VisualElement>("slot-0"));
        slots.Add(root.Q<VisualElement>("slot-1"));
        slots.Add(root.Q<VisualElement>("slot-2"));
    }

    public void Bind()
    {
        foreach (var slot in slots)
        {
            if (slot == null)
            {
                continue;
            }
            slot.UnregisterCallback<ClickEvent>(OnSlotClicked);
            slot.RegisterCallback<ClickEvent>(OnSlotClicked);
            slot.UnregisterCallback<ContextClickEvent>(OnSlotContextClicked);
            slot.RegisterCallback<ContextClickEvent>(OnSlotContextClicked);
            slot.UnregisterCallback<MouseDownEvent>(OnSlotMouseDown);
            slot.RegisterCallback<MouseDownEvent>(OnSlotMouseDown);
        }
    }

    public void Refresh()
    {
        IReadOnlyList<InventoryItemData> items = Array.Empty<InventoryItemData>();
        if (InventoryManager.Instance != null)
        {
            items = InventoryManager.Instance.GetItems();
        }

        for (var index = 0; index < slots.Count; index++)
        {
            var slot = slots[index];
            if (slot == null)
            {
                continue;
            }

            var item = index < items.Count ? items[index] : null;
            slot.userData = item != null ? item.id : null;
            slot.EnableInClassList("full", item != null);
            slot.EnableInClassList("empty", item == null);

            var icon = slot.Q<Image>("slot-icon");
            if (icon == null)
            {
                icon = new Image { name = "slot-icon" };
                icon.AddToClassList("slot-icon");
                icon.pickingMode = PickingMode.Ignore;
                icon.focusable = false;
                slot.Add(icon);
            }

            var label = slot.Q<Label>("slot-label");
            if (label == null)
            {
                label = new Label { name = "slot-label" };
                label.AddToClassList("slot-label");
                label.pickingMode = PickingMode.Ignore;
                label.focusable = false;
                slot.Add(label);
            }

            var selected = item != null
                && InventoryManager.Instance != null
                && item.id == InventoryManager.Instance.SelectedItemId;
            var itemIcon = item != null ? ResolveIcon(item.id) : null;
            var hasIcon = itemIcon != null;
            slot.EnableInClassList("selected", selected);
            icon.sprite = hasIcon ? itemIcon : null;
            icon.style.display = hasIcon ? DisplayStyle.Flex : DisplayStyle.None;
            label.text = item == null ? string.Empty : GetSlotLabel(item);
            label.style.display = item == null || hasIcon ? DisplayStyle.None : DisplayStyle.Flex;
            slot.style.marginRight = index == slots.Count - 1 ? 0 : 8;
            slot.pickingMode = item == null ? PickingMode.Ignore : PickingMode.Position;
            slot.focusable = item != null;
        }
    }

    public void SetItemIcons(
        Sprite staffKeyIcon,
        Sprite libraryKeyIcon,
        Sprite wornBookIcon,
        Sprite floppyDiskIcon,
        Sprite basementCodeIcon,
        Sprite valveHandleIcon)
    {
        SetItemIcon("staff_key", staffKeyIcon);
        SetItemIcon("library_key", libraryKeyIcon);
        SetItemIcon("worn_book", wornBookIcon);
        SetItemIcon("floppy_disk", floppyDiskIcon);
        SetItemIcon("basement_code", basementCodeIcon);
        SetItemIcon("valve_handle", valveHandleIcon);
    }

    public void RefreshLantern(
        VisualElement lanternIcon,
        InventoryManager inventory,
        GameManager gameManager,
        string itemId,
        Sprite notObtained,
        Sprite obtained,
        Sprite active)
    {
        if (lanternIcon == null)
        {
            return;
        }

        var hasLantern = inventory != null && inventory.HasItem(itemId);
        if (!hasLantern && gameManager != null)
        {
            hasLantern = gameManager.HasFlag(GameFlagNames.HasFlashlight);
        }

        var isActive = hasLantern
            && gameManager != null
            && gameManager.HasFlag(GameFlagNames.FlashlightActive);
        var sprite = isActive && active != null
            ? active
            : hasLantern && obtained != null
                ? obtained
                : notObtained;
        lanternIcon.style.backgroundImage = sprite != null
            ? new StyleBackground(sprite)
            : new StyleBackground();
        lanternIcon.style.opacity = hasLantern ? 1f : 0.9f;
    }

    public void SetVisible(bool visible)
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void OnSlotClicked(ClickEvent evt)
    {
        if (UIManager.Instance != null && UIManager.Instance.IsStoryOverlayVisible())
        {
            evt.StopPropagation();
            return;
        }

        var slot = ResolveSlot(evt.target as VisualElement);
        var itemId = slot != null ? slot.userData as string : null;
        if (string.IsNullOrEmpty(itemId) || InventoryManager.Instance == null)
        {
            return;
        }

        var item = InventoryManager.Instance.GetItemById(itemId);
        if (item == null)
        {
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SFXCue.UiClick);
        }

        if (InventoryManager.Instance.SelectedItemId == itemId)
        {
            InventoryManager.Instance.DeselectSelectedItem();
            showFeedback($"{item.displayName} deselected.", 1.1f);
            Refresh();
            return;
        }

        InventoryManager.Instance.SelectItem(itemId);
        showFeedback($"{item.displayName} selected.", 1.1f);
        Refresh();
    }

    private void OnSlotContextClicked(ContextClickEvent evt)
    {
        if (UIManager.Instance != null && UIManager.Instance.IsStoryOverlayVisible())
        {
            evt.StopPropagation();
            return;
        }
        InspectSlot(evt.target as VisualElement, evt);
    }

    private void OnSlotMouseDown(MouseDownEvent evt)
    {
        if (evt.button == (int)MouseButton.RightMouse)
        {
            InspectSlot(evt.target as VisualElement, evt);
        }
    }

    private void InspectSlot(VisualElement target, EventBase evt)
    {
        if (UIManager.Instance != null && UIManager.Instance.IsStoryOverlayVisible())
        {
            evt.StopPropagation();
            return;
        }

        var slot = ResolveSlot(target);
        var itemId = slot != null ? slot.userData as string : null;
        if (string.IsNullOrEmpty(itemId) || InventoryManager.Instance == null)
        {
            return;
        }

        var item = InventoryManager.Instance.GetItemById(itemId);
        if (item == null)
        {
            return;
        }

        var reality = RealityManager.Instance != null
            ? RealityManager.Instance.CurrentReality
            : RealityType.Normal;
        var description = item.GetDescriptionForReality(reality);

        if (item.id.Equals("worn_book", StringComparison.OrdinalIgnoreCase)
            && GameManager.Instance != null
            && !GameManager.Instance.HasFlag(GameFlagNames.FloppyDiskRecovered))
        {
            var disk = new InventoryItemData
            {
                id = "floppy_disk",
                displayName = "Floppy Disk",
                description = "A floppy disk hidden between the Worn Book's final pages.",
                descriptionInNormalReality = "The disk was tucked into the back pages carefully, where an ordinary reader would not look.",
                descriptionInOtherReality = "A message is waiting on the disk. Someone placed it here to survive a memory I was avoiding.",
                isKeyItem = true
            };

            if (!InventoryManager.Instance.HasItem(disk.id))
            {
                InventoryManager.Instance.AddItem(disk);
                GameManager.Instance.SetFlag(GameFlagNames.FloppyDiskRecovered, true);
                description = "Between the final pages, I find a floppy disk. The book was hiding more than an ordinary story.";
            }
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            description = $"I turn the {item.displayName} over, but find nothing new.";
        }

        showFeedback(description, 2f);
        Refresh();
        evt.StopPropagation();
    }

    private static VisualElement ResolveSlot(VisualElement target)
    {
        var slot = target;
        while (slot != null && !slot.ClassListContains("inventory-slot"))
        {
            slot = slot.parent;
        }
        return slot;
    }

    private void SetItemIcon(string itemId, Sprite icon)
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            return;
        }

        if (icon == null)
        {
            itemIconsById.Remove(itemId);
            return;
        }

        itemIconsById[itemId] = icon;
    }

    private Sprite ResolveIcon(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            return null;
        }

        itemIconsById.TryGetValue(itemId, out var icon);
        return icon;
    }

    private static string GetSlotLabel(InventoryItemData item)
    {
        if (item == null)
        {
            return string.Empty;
        }
        if (!string.IsNullOrWhiteSpace(item.displayName))
        {
            var displayName = item.displayName.Trim();
            if (displayName.Contains("Key", StringComparison.OrdinalIgnoreCase))
            {
                return "K";
            }
            return displayName.Substring(0, 1).ToUpperInvariant();
        }
        return item.id != null && item.id.Length > 0
            ? item.id.Substring(0, 1).ToUpperInvariant()
            : "I";
    }
}
