using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateForest()
    {
        var forest = new RoomData
        {
            id = GameManager.ForestRoomId,
            displayName = "Forest",
            connectedRoomIds = new List<string> { GameManager.BasementRoomId },
            lightingProfile = CreateLightingProfile(
                0.28f,
                Color.white,
                0.28f,
                Color.white)
        };

        forest.interactables.Add(new InteractableData
        {
            id = "forest_advance",
            displayName = "Forest Path",
            description = "The path continues between the trees.",
            descriptionInNormalReality = "Another step brings the distant lights closer and the building farther away.",
            descriptionInOtherReality = "The path feels shorter than memory, yet the way back keeps fading.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.ForestProgressAdvanced
        });

        forest.interactables.Add(new InteractableData
        {
            id = "basement_exit_door",
            displayName = "Basement Exit Door",
            description = "Return through the last threshold into the Basement.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.BasementRoomId,
            resultFlag = GameFlagNames.BasementExitUnlocked
        });

        forest.interactables.Add(new InteractableData
        {
            id = "forest_revelation_letter",
            displayName = "Forest Revelation Letter",
            description = "A letter rests on the table in my father's handwriting.",
            descriptionInNormalReality = "The handwriting is unmistakable. Whatever I feared, it is waiting here in words.",
            descriptionInOtherReality = "The letter has been waiting for me to stop looking past it.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.ForestLetterRead
        });

        return forest;
    }
}
