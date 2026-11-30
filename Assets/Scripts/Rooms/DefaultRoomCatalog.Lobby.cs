using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateLobby()
    {
        var lobby = new RoomData
        {
            id = GameManager.LobbyRoomId,
            displayName = "Lobby",
            connectedRoomIds = new List<string> { GameManager.HallwayRoomId },
            lightingProfile = CreateLightingProfile(
                1f,
                new Color(1f, 0.96f, 0.82f),
                0.78f,
                new Color(0.72f, 0.68f, 0.92f))
        };

        lobby.interactables.Add(new InteractableData
        {
            id = "memory_01_family_picture",
            displayName = "Family Picture",
            description = "An old family picture rests inside a dust-covered frame.",
            descriptionInNormalReality = "My father and I stand side by side. I remember the day, but not what I felt.",
            descriptionInOtherReality = "The picture feels warmer here, as if someone is still waiting inside the memory.",
            memoryId = GameFlagNames.Memory_01,
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.Memory_01
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "staff_key",
            itemId = "staff_key",
            displayName = "Staff Key",
            description = "A brass key marked with the building's faded staff insignia.",
            interactionType = InteractionType.Pickup,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            resultFlag = GameFlagNames.HasStaffKey,
            consumeAfterUse = true
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "front_door",
            displayName = "Front Door",
            description = "A heavy inner door. Its old brass lock is still waiting for the staff key.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            requiredItemId = "staff_key",
            consumeRequiredItemOnUse = true,
            resultFlag = GameFlagNames.DoorOpened
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "hallway_entrance",
            displayName = "Main Hallway Entrance",
            description = "The corridor waits beyond the door, too dark to feel familiar.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.HallwayRoomId
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "reception_bell",
            displayName = "Reception Bell",
            description = "An old reception bell, polished clean by years of waiting.",
            descriptionInNormalReality = "No one has answered the bell for a long time. I rang it anyway.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = false
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "scattered_newspapers",
            displayName = "Scattered Newspapers",
            description = "Damp newspapers cover the floor like abandoned conversations.",
            descriptionInNormalReality = "One visible line survives the damp: '...the search continues...'.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = false
        });

        lobby.interactables.Add(new InteractableData
        {
            id = "key_cabinet",
            displayName = "Key Cabinet",
            description = "An empty key cabinet, each hook still marked with a faded label.",
            descriptionInNormalReality = "Dozens of keys once hung here. The empty hooks look like a building after everyone left at once.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = false
        });

        return lobby;
    }
}
