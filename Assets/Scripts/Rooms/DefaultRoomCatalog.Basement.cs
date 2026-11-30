using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateBasement()
    {
        var basement = new RoomData
        {
            id = GameManager.BasementRoomId,
            displayName = "Basement",
            connectedRoomIds = new List<string> { GameManager.LibraryRoomId, GameManager.LobbyRoomId },
            lightingProfile = CreateLightingProfile(
                0.06f,
                new Color(1f, 0.82f, 0.58f),
                0.045f,
                new Color(0.58f, 0.68f, 0.82f),
                true,
                0.32f,
                0.26f)
        };

        AddBasementInteractables(basement);
        return basement;
    }

    private static void AddBasementInteractables(RoomData basement)
    {
        basement.interactables.Add(new InteractableData
        {
            id = "toolbox",
            displayName = "Toolbox",
            description = "An old toolbox, sealed by rust and time.",
            descriptionInNormalReality = "The toolbox is rusted shut. It looks like it has not been opened for years.",
            descriptionInOtherReality = "The toolbox is open. Inside, worn tools seem to preserve memories of the orchard and a working life.",
            memoryId = GameFlagNames.Memory_05,
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.Memory_05,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "storage_shelf_left",
            displayName = "Storage Shelves",
            description = "The left shelves are packed with old boxes and rusted tools.",
            descriptionInNormalReality = "Boxes labeled years ago collect moisture and dust.",
            descriptionInOtherReality = "The same shelves feel re-sorted by memories that do not belong to this place.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BasementShelfLeftExplored,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "storage_shelf_right",
            displayName = "Storage Shelves",
            description = "The right shelves hold broken parts and forgotten belongings.",
            descriptionInNormalReality = "Everything is stacked in practical silence.",
            descriptionInOtherReality = "The arrangement feels deliberate, as if trying to hide one specific memory.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BasementShelfRightExplored,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "personal_effects_box",
            displayName = "Personal Effects Box",
            description = "A cardboard box marked as personal effects.",
            descriptionInNormalReality = "The label says PERSONAL. Photos and papers are tucked inside.",
            descriptionInOtherReality = "The same label now reads MIND. The contents no longer agree with each other.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BasementEvidenceFound,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "pipelines",
            displayName = "Pipelines",
            description = "The pipe network rattles with contained pressure.",
            descriptionInNormalReality = "The pipes are old but intact enough to carry pressure.",
            descriptionInOtherReality = "Cracks run across the metal like open veins.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BasementPipelinesExplored,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "pressure_release_valve",
            displayName = "Pressure Release Valve",
            description = "A release valve missing its handle.",
            descriptionInNormalReality = "The valve can be repaired if I place the missing handle.",
            descriptionInOtherReality = "In this reality the mechanism is warped and unstable.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            requiredItemId = "valve_handle",
            consumeRequiredItemOnUse = true,
            resultFlag = GameFlagNames.PressureValveRepaired,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "ambulance_lights",
            displayName = "Ambulance Lights",
            description = "Red and blue reflections pulse in short, broken intervals.",
            descriptionInOtherReality = "The flashes drag a memory I cannot hold steady.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.AmbulanceMemoryTriggered
        });

        basement.interactables.Add(new InteractableData
        {
            id = "denial_manifestation",
            displayName = "Denial Manifestation",
            description = "A distorted shape trembles in front of the exit.",
            descriptionInOtherReality = "It does not attack. It only refuses to let me pass.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.DenialManifestationVisible,
            requiresLantern = true
        });

        basement.interactables.Add(new InteractableData
        {
            id = "forest_exit_door",
            displayName = "Forest Exit Door",
            description = "A hidden path becomes accessible once the denial manifestation is rejected.",
            descriptionInNormalReality = "The path is clear now. A trail to the forest waits beyond.",
            descriptionInOtherReality = "The steam burns here. I cannot pass through it.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            linkedRoomId = GameManager.ForestRoomId,
            resultFlag = GameFlagNames.ForestExitUnlocked
        });

        basement.interactables.Add(new InteractableData
        {
            id = "library_exit_door",
            displayName = "Library Exit Door",
            description = "Return to the Library.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.LibraryRoomId,
            resultFlag = GameFlagNames.BasementExitUnlocked
        });

        basement.interactables.Add(new InteractableData
        {
            id = "box_with_tubes_cables_syringes",
            displayName = "Box with Tubes, Cables and Syringes",
            description = "A box with tubes, cables and syringes. It seems it hasn't been used in years.",
            descriptionInOtherReality = "The box glows with a faint light. It contains memories of a painful past.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            //interactableInNormalReality = true,
            //interactableInOtherReality = true,
            requiresLantern = true
        });
    }
}
