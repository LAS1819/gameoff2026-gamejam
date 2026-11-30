using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateHallway()
    {
        var hallway = new RoomData
        {
            id = GameManager.HallwayRoomId,
            displayName = "Main Hallway",
            connectedRoomIds = new List<string> { GameManager.LobbyRoomId },
            lightingProfile = CreateLightingProfile(
                0.90f,
                new Color(1f, 0.96f, 0.82f),
                0.58f,
                new Color(0.72f, 0.68f, 0.92f))
        };

        AddHallwayInteractables(hallway);
        return hallway;
    }

    private static void AddHallwayInteractables(RoomData hallway)
    {
        hallway.interactables.Add(new InteractableData
        {
            id = "memory_02_ammonite_stain",
            displayName = "Ammonite Stain",
            description = "A damp mark curls across the wall like an ammonite.",
            descriptionInOtherReality = "For a moment, the stain becomes a fossil in my hands and the sound of my father's voice returns with it.",
            memoryId = GameFlagNames.Memory_02,
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.Memory_02
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "hallway_obstacle",
            displayName = "Hallway Obstacle",
            description = "A shape fills the corridor. It does not move, yet the path feels sealed.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            resultFlag = GameFlagNames.RealityUnlocked
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "shift_trigger",
            displayName = "Shifting Point",
            description = "The corridor seems to hesitate here, as if one memory could replace another.",
            interactionType = InteractionType.Toggle,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.ShiftPerformed
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "lobby_exit",
            displayName = "Lobby Exit",
            description = "Return to the lobby.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.LobbyRoomId
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "library_door",
            displayName = "Library Door",
            description = "A locked Library door waits half-hidden in the corridor.",
            descriptionInOtherReality = "The door remembers the key, even if I still do not know where it is.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            requiredItemId = "library_key",
            consumeRequiredItemOnUse = true,
            resultFlag = GameFlagNames.LibraryDoorUnlocked,
            linkedRoomId = GameManager.LibraryRoomId,
            consumeAfterUse = false
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "bedroom_door",
            displayName = "Bedroom Door",
            description = "A familiar bedroom door stands where the corridor should be empty.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.BedroomRoomId
        });

        hallway.interactables.Add(new InteractableData
        {
            id = "ashtray",
            displayName = "Ashtray",
            description = "The ashtray is clean. Not a single cigarette has been left behind.",
            descriptionInOtherReality = "Ash covers the dish, but there are no cigarettes. Something has vanished and left the proof behind.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });
    }
}
