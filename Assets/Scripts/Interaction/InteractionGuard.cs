using System;
using UnityEngine;

internal static class InteractionGuard
{
    public static bool CanProcess(InteractableData interactable)
    {
        if (interactable.requiresLantern)
        {
            var roomAllowed = RoomManager.Instance != null
                && RoomManager.Instance.CurrentRoom != null
                && RoomManager.Instance.CurrentRoom.id.Equals(
                    GameManager.BasementRoomId,
                    StringComparison.OrdinalIgnoreCase);
            var gameManager = GameManager.Instance;
            var lanternActive = gameManager != null
                && gameManager.HasFlag(GameFlagNames.FlashlightActive);
            var hasLantern = gameManager != null
                && gameManager.HasFlag(GameFlagNames.HasFlashlight);

            if (!roomAllowed || !hasLantern || !lanternActive)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(SFXCue.UiDenied);
                }
                ShowFeedback(InteractionFeedbackText.Pick(
                    "I can barely make out the shape of it. I need the flashlight.",
                    "The dark is hiding too much. I should turn on the flashlight.",
                    "I cannot understand this without a little light."), 1.8f);
                return false;
            }
        }

        if (RoomManager.Instance == null || RoomManager.Instance.IsInteractableVisible(interactable))
        {
            return true;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SFXCue.UiDenied);
        }
        ShowBlockedInteractionFeedback(interactable);
        return false;
    }

    public static bool HasRequiredItem(InteractableData interactable)
    {
        if (string.IsNullOrEmpty(interactable.requiredItemId))
        {
            return true;
        }

        if (GameManager.Instance != null
            && !string.IsNullOrEmpty(interactable.resultFlag)
            && GameManager.Instance.HasFlag(interactable.resultFlag))
        {
            return true;
        }

        if (InventoryManager.Instance == null || !InventoryManager.Instance.HasItem(interactable.requiredItemId))
        {
            Debug.LogWarning($"Missing required item for {interactable.id}: {interactable.requiredItemId}");
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(SFXCue.UiDenied);
            }
            ShowFeedback(InteractionFeedbackText.Pick(
                "Something is missing. I cannot do this yet.",
                "I am close, but I still need another item.",
                "I cannot solve this with my hands empty."), 1.5f);
            return false;
        }

        var selectedItemId = InventoryManager.Instance.SelectedItemId;
        if (string.IsNullOrEmpty(selectedItemId) || !selectedItemId.Equals(interactable.requiredItemId, StringComparison.OrdinalIgnoreCase))
        {
            var requiredItem = InventoryManager.Instance.GetItemById(interactable.requiredItemId);
            var requiredName = requiredItem != null && !string.IsNullOrWhiteSpace(requiredItem.displayName)
                ? requiredItem.displayName
                : interactable.requiredItemId;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(SFXCue.UiDenied);
            }
            ShowFeedback(InteractionFeedbackText.Pick(
                $"The {requiredName} should be the right item. I need to select it first.",
                $"I think this needs the {requiredName}.",
                $"I should select the {requiredName} before trying again."), 1.5f);
            return false;
        }

        return true;
    }

    private static void ShowBlockedInteractionFeedback(InteractableData interactable)
    {
        if (!interactable.id.Equals("bedroom_door", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (RoomManager.Instance == null || RoomManager.Instance.CurrentRoom == null)
        {
            return;
        }

        if (!RoomManager.Instance.CurrentRoom.id.Equals(GameManager.HallwayRoomId, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (RealityManager.Instance != null && RealityManager.Instance.CurrentReality == RealityType.OtherSide)
        {
            return;
        }

        ShowFeedback(InteractionFeedbackText.Pick(
            "The corridor is sealed from this side of reality.",
            "Something in this reality still blocks the way.",
            "The path exists, but I cannot reach it from here."), 1.5f);
    }

    private static void ShowFeedback(string message, float duration)
    {
        if (UIManager.Instance == null)
        {
            return;
        }

        UIManager.Instance.ShowFeedback(message, duration);
    }
}
