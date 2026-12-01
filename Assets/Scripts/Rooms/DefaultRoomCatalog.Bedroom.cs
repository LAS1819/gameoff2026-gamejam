using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateBedroom()
    {
        var bedroom = new RoomData
        {
            id = GameManager.BedroomRoomId,
            displayName = "Bedroom",
            connectedRoomIds = new List<string> { GameManager.HallwayRoomId },
            lightingProfile = CreateLightingProfile(
                0.58f,
                new Color(1f, 0.94f, 0.78f),
                0.42f,
                new Color(0.72f, 0.68f, 0.92f))
        };

        AddBedroomInteractables(bedroom);
        return bedroom;
    }

    private static void AddBedroomInteractables(RoomData bedroom)
    {
        bedroom.interactables.Add(new InteractableData
        {
            id = "memory_03_closed_window",
            displayName = "Closed Window",
            description = "The window has been sealed from the outside.",
            descriptionInOtherReality = "Beyond the bricks, I remember my father waiting patiently for me to open the door.",
            memoryId = GameFlagNames.Memory_03,
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.Memory_03
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "nightstand",
            displayName = "Nightstand",
            description = "A small nightstand holds a few belongings, including a practical flashlight.",
            itemId = "flashlight_tool",
            interactionType = InteractionType.Pickup,
            resultFlag = GameFlagNames.HasFlashlight,
            consumeAfterUse = false,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "ceiling_light",
            displayName = "Ceiling Light",
            description = "A worn ceiling light hangs above the bed, almost bright enough to make the room honest.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BedroomLightOn
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "switch",
            displayName = "Light Switch",
            description = "The light switch remains in reach. It feels safer to leave it on.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BedroomLightOn
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "wardrobe",
            displayName = "Wardrobe",
            description = "An old wardrobe. Its closed doors have been keeping something out of sight.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BedroomWardrobeOpened
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "wardrobe_monster",
            displayName = "Monster",
            description = "A shape made of refusal and shadow blocks the wardrobe.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "window",
            displayName = "Window",
            description = "The window looks out into a sealed and impossible darkness.",
            descriptionInNormalReality = "Nothing moves outside. The silence feels familiar, though it should not.",
            descriptionInOtherReality = "The glass no longer reflects the room. Something in the darkness is trying to remember me.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "bedroom_computer_tower",
            displayName = "Computer Tower",
            description = "An old tower waits beneath the desk. Its last task may still be unfinished.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "bedroom_computer_monitor",
            displayName = "Computer Monitor",
            description = "The dark monitor retains the quiet presence of something recently used.",
            descriptionInNormalReality = "The monitor is dark, but the machine still seems to be waiting.",
            descriptionInOtherReality = "Even powered off, the screen seems to hold an answer I avoided reading.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "flashlight_tool",
            displayName = "Flashlight",
            description = "A practical flashlight, worn from use. The Basement may not forgive me if I forget it.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            resultFlag = GameFlagNames.HasFlashlight,
            consumeAfterUse = false
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "library_key",
            itemId = "library_key",
            displayName = "Library Key",
            description = "A small key hidden where the wardrobe used to keep things safe.",
            interactionType = InteractionType.Pickup,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.HasLibraryKey,
            consumeAfterUse = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "hallway_exit",
            displayName = "Hallway Exit",
            description = "Leave the bedroom and return to the Hallway.",
            descriptionInNormalReality = "The door leads back to the quiet corridor. Part of me expects someone to be waiting there.",
            descriptionInOtherReality = "The same door opens onto a hallway that remembers a different version of this room.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.HallwayRoomId
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "poster_1",
            displayName = "Yellow-Haired Hero Poster",
            description = "A childhood hero poster has survived where more important things did not.",
            descriptionInNormalReality = "The yellow-haired hero still promises that someone stronger will arrive in time.",
            descriptionInOtherReality = "The bright figure has faded into a memory of the child who once believed rescue was certain.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });

        bedroom.interactables.Add(new InteractableData
        {
            id = "bed",
            displayName = "Bed",
            description = "A neatly made bed that has not offered real rest for a long time.",
            descriptionInNormalReality = "The sheets are carefully arranged, as if someone still expects the room to be used.",
            descriptionInOtherReality = "The bed feels cold with an absence that sleep cannot repair.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true
        });
    }
}
