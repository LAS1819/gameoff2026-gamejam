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
            descriptionInNormalReality = "The toolbox is shut. Rust has settled into the lid as if no one will need these tools again.",
            descriptionInOtherReality = "The box is open. The worn tools carry the quiet pride of a life spent repairing and growing things.",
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
            description = "Old boxes and rusted tools fill the left shelves.",
            descriptionInNormalReality = "The labels have faded, but the boxes were once stored with care.",
            descriptionInOtherReality = "The boxes have been rearranged by memory. Every label points toward something I do not want to remember.",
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
            description = "Broken parts and forgotten belongings crowd the right shelves.",
            descriptionInNormalReality = "Everything is stacked with practical patience, as if the work might resume tomorrow.",
            descriptionInOtherReality = "The arrangement feels deliberate. Something small is being hidden among all this abandoned repair.",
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
            description = "A cardboard box is labeled for personal effects.",
            descriptionInNormalReality = "Photos and papers wait inside, preserved for someone who never returned.",
            descriptionInOtherReality = "The label shifts in the dark. What was kept here does not feel like an object anymore.",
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
            description = "The pipe network rattles under pressure it should no longer contain.",
            descriptionInNormalReality = "The old pipes are intact, though the building seems to breathe through them.",
            descriptionInOtherReality = "Cracks split the metal like veins. The steam knows where the denial is hiding.",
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
            description = "A pressure valve is missing its handle.",
            descriptionInNormalReality = "The valve can still turn. It needs the handle that someone removed.",
            descriptionInOtherReality = "The mechanism is warped here, but it does not belong to this reality anymore.",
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
            descriptionInOtherReality = "The lights repeat without a siren I can fully hear. A memory is trapped inside the flashes.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.AmbulanceMemoryTriggered
        });

        basement.interactables.Add(new InteractableData
        {
            id = "denial_manifestation",
            displayName = "Denial Manifestation",
            description = "A distorted shape blocks the path forward.",
            descriptionInOtherReality = "It does not attack. It is my refusal given a shape I can finally see.",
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
            description = "A hidden route waits beyond the Basement once the obstruction is gone.",
            descriptionInNormalReality = "The path is clear. Beyond the door, a forest waits like a memory at the edge of sleep.",
            descriptionInOtherReality = "The steam is too close here. I need to cross through the reality where it has no hold.",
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
            description = "A box of tubes, cables, and syringes has been sealed beneath the dust.",
            descriptionInOtherReality = "The objects surface as echoes of a painful day, their shapes more certain than the memory around them.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            requiresLantern = true
        });
    }
}
