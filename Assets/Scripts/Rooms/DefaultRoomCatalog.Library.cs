using System.Collections.Generic;
using UnityEngine;

public static partial class DefaultRoomCatalog
{
    private static RoomData CreateLibrary()
    {
        var library = new RoomData
        {
            id = GameManager.LibraryRoomId,
            displayName = "Library",
            connectedRoomIds = new List<string> { GameManager.HallwayRoomId },
            lightingProfile = CreateLightingProfile(
                0.84f,
                new Color(1f, 0.94f, 0.78f),
                0.56f,
                new Color(0.68f, 0.72f, 0.88f))
        };

        AddLibraryInteractables(library);
        return library;
    }

    private static void AddLibraryInteractables(RoomData library)
    {
        library.interactables.Add(new InteractableData
        {
            id = "clock",
            displayName = "Clock",
            description = "An old clock with no hands. Time should pass, but the room disagrees.",
            descriptionInNormalReality = "The clock's hands are gone. Dust has begun to collect where the hours should have been.",
            descriptionInOtherReality = "The hands return, frozen at 11:30. The memory refuses to move beyond that moment.",
            memoryId = GameFlagNames.Memory_04,
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.Memory_04
        });

        library.interactables.Add(new InteractableData
        {
            id = "worn_book",
            itemId = "worn_book",
            displayName = "Worn Book",
            description = "A worn book half-hidden among the shelves, preserved more carefully than the rest.",
            descriptionInNormalReality = "The damaged cover makes it easy to overlook, but the book has been waiting to be opened.",
            descriptionInOtherReality = "The spine does not belong to the shelf. It remembers a place in the room that was hidden from me.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = false,
            resultFlag = GameFlagNames.WornBookFound,
            consumeAfterUse = true
        });

        library.interactables.Add(new InteractableData
        {
            id = "shelf_interactive",
            displayName = "Interactive Shelf",
            description = "A narrow gap interrupts the shelf, as if one book never returned.",
            descriptionInNormalReality = "The shelf is balanced and ordinary, except for the space that should not be empty.",
            descriptionInOtherReality = "The gap has the exact shape of the Worn Book. The room seems to expect it back.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.LibraryShelfActivated
        });

        library.interactables.Add(new InteractableData
        {
            id = "shelf_secret_door",
            displayName = "Shelf Secret Door",
            description = "A section of shelving sits where the wall should be continuous.",
            descriptionInNormalReality = "For now, the shelf looks fixed in place. The room keeps its secret well.",
            descriptionInOtherReality = "The shelf shifts as if the building remembers a passage hidden behind it.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.LibrarySecretRevealed
        });

        library.interactables.Add(new InteractableData
        {
            id = "shelf_right",
            displayName = "Right Shelf",
            description = "Records and old books have been arranged with deliberate care.",
            descriptionInNormalReality = "Everything is catalogued, dated, and almost too carefully preserved.",
            descriptionInOtherReality = "The titles no longer match their contents. Even memory has been misfiled here.",
            interactionType = InteractionType.Examine,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.LibraryMemoriesObserved
        });

        library.interactables.Add(new InteractableData
        {
            id = "basement_door",
            displayName = "Basement Door",
            description = "A heavy door waits behind the moving shelf, leading below the building.",
            descriptionInNormalReality = "There should be only a wall here, yet the floor still bears the marks of a hidden door.",
            descriptionInOtherReality = "The door has returned with the memory of the passage beneath it.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            resultFlag = GameFlagNames.BasementUnlocked,
            consumeAfterUse = false,
            linkedRoomId = GameManager.BasementRoomId
        });

        library.interactables.Add(new InteractableData
        {
            id = "hallway_exit",
            displayName = "Hallway Exit",
            description = "Return to the hallway.",
            interactionType = InteractionType.Transition,
            visibleInNormalReality = true,
            visibleInOtherReality = true,
            linkedRoomId = GameManager.HallwayRoomId
        });

        library.interactables.Add(new InteractableData
        {
            id = "code_panel",
            displayName = "Code Panel",
            description = "A small keypad controls the hidden Basement door.",
            descriptionInOtherReality = "The code is four digits, preserved somewhere the building hoped I would remember.",
            interactionType = InteractionType.Use,
            visibleInNormalReality = false,
            visibleInOtherReality = true,
            requiredItemId = "basement_code",
            consumeRequiredItemOnUse = true,
            resultFlag = GameFlagNames.BasementCodeUsed
        });
    }
}
