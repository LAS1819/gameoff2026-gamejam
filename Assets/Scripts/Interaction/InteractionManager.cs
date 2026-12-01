using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }

    public event Action<string, InteractableData> InteractionResolved;

    private readonly HashSet<string> consumedInteractables = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool TryInteract(string interactableId)
    {
        if (string.IsNullOrEmpty(interactableId))
        {
            return false;
        }

        RoomData room = null;
        if (RoomManager.Instance != null)
        {
            room = RoomManager.Instance.CurrentRoom;
        }
        if (room == null)
        {
            return false;
        }

        var interactable = room.interactables.Find(item => item != null && item.id == interactableId);
        if (interactable == null)
        {
            Debug.LogWarning($"Interactable not found: {interactableId}");
            return false;
        }

        return TryInteract(interactable, null);
    }

    public bool TryInteract(InteractableData interactable, GameObject sourceObject = null)
    {
        if (interactable == null || string.IsNullOrEmpty(interactable.id))
        {
            return false;
        }

        if (UIManager.Instance != null && UIManager.Instance.IsStoryOverlayVisible())
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(interactable.memoryId)
            && interactable.interactionType == InteractionType.Examine)
        {
            if (!InteractionGuard.CanProcess(interactable))
            {
                return false;
            }

            ShowFeedback(InteractionFeedbackText.Pick(
                $"The {interactable.displayName} feels important. I should examine it more closely.",
                $"There is more to the {interactable.displayName} than I can understand at a glance.",
                $"I should take a closer look at the {interactable.displayName}."), 1.5f);
            return true;
        }

        if (IsAlreadyCollected(interactable))
        {
            ShowFeedback(InteractionFeedbackText.Pick(
                "I have already taken everything I need from here.",
                "There is nothing left to collect.",
                "I already have what mattered here."), 1.5f);
            return true;
        }

        if (IsConsumed(interactable.id))
        {
            return false;
        }

        if (!InteractionGuard.CanProcess(interactable))
        {
            return false;
        }

        if (!InteractionGuard.HasRequiredItem(interactable))
        {
            return false;
        }

        var selectedItemId = InventoryManager.Instance != null
            ? InventoryManager.Instance.SelectedItemId
            : null;

        var wasResolved = InteractionResolver.Resolve(interactable, sourceObject, MarkConsumed);
        if (wasResolved)
        {
            if (!string.IsNullOrEmpty(selectedItemId) && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(SFXCue.ItemUse);
            }

            ClearSelectionAfterInteraction();
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.RefreshInteractables();
            }

            if (InteractionResolved != null)
            {
                InteractionResolved.Invoke(interactable.id, interactable);
            }
        }

        return wasResolved;
    }

    public bool TryExamine(InteractableData interactable)
    {
        if (interactable == null || string.IsNullOrEmpty(interactable.id))
        {
            return false;
        }

        if (UIManager.Instance != null && UIManager.Instance.IsStoryOverlayVisible())
        {
            return true;
        }

        if (IsConsumed(interactable.id))
        {
            return false;
        }

        if (!InteractionGuard.CanProcess(interactable))
        {
            return false;
        }

        var wasResolved = InteractionResolver.ResolveExamineOnly(interactable);
        if (wasResolved)
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.RefreshInteractables();
            }

            if (InteractionResolved != null)
            {
                InteractionResolved.Invoke(interactable.id, interactable);
            }
        }

        return wasResolved;
    }

    public bool IsConsumed(string interactableId)
    {
        return !string.IsNullOrEmpty(interactableId) && consumedInteractables.Contains(interactableId);
    }

    private static bool IsAlreadyCollected(InteractableData interactable)
    {
        if (interactable == null || interactable.interactionType != InteractionType.Pickup)
        {
            return false;
        }

        var itemId = string.IsNullOrEmpty(interactable.itemId) ? interactable.id : interactable.itemId;
        if (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(itemId))
        {
            return true;
        }

        if (!string.IsNullOrEmpty(interactable.resultFlag) && GameManager.Instance != null && GameManager.Instance.HasFlag(interactable.resultFlag))
        {
            return true;
        }

        return false;
    }

    public void ResetRuntimeState()
    {
        consumedInteractables.Clear();
    }

    private static void ClearSelectionAfterInteraction()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.DeselectSelectedItem();
        }
    }

    private void MarkConsumed(string interactableId)
    {
        if (!string.IsNullOrEmpty(interactableId))
        {
            consumedInteractables.Add(interactableId);
        }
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
