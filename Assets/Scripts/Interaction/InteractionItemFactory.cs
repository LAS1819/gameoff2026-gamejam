internal static class InteractionItemFactory
{
    public static InventoryItemData CreateWornBook()
    {
        return new InventoryItemData
        {
            id = "worn_book",
            displayName = "Worn Book",
            description = "A worn book with something hidden between its final pages.",
            descriptionInNormalReality = "The cover is damaged, but the pages have been preserved with unusual care.",
            descriptionInOtherReality = "The book feels like a shelf in the building's memory, holding one item that needs to be found.",
            isKeyItem = true
        };
    }

    public static InventoryItemData CreateBasementCode()
    {
        return new InventoryItemData
        {
            id = "basement_code",
            displayName = "Basement Code",
            description = "A notebook page carrying a four-digit Basement access code.",
            descriptionInNormalReality = "The code was written deliberately, in a hand that trusted it would be needed later.",
            descriptionInOtherReality = "The numbers remain sharp while the rest of the page fades. The building wants this way open.",
            isKeyItem = true
        };
    }

    public static InventoryItemData CreateValveHandle()
    {
        return new InventoryItemData
        {
            id = "valve_handle",
            displayName = "Valve Handle",
            description = "A heavy metal handle found among forgotten personal effects.",
            descriptionInNormalReality = "The handle is cold and solid. It should fit the pressure valve downstairs.",
            descriptionInOtherReality = "The metal trembles as if it remembers the moment the pressure began.",
            isKeyItem = true
        };
    }
}
