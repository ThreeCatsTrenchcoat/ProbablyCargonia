namespace ProbablyCargonia.Contents.Items;

public class ElementTestCrate
{
    public static GameItem CreateElementCrate()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Element Crate")
            .SetSpriteAndShapeFromMod("ProbablyCargonia", "health_pack");
        item.name = "Element Crate";
        item.SetGameItemType("CHEMICAL_SUPPLIES");
        item.SetValue(50L);
        item.shortDescription = LocHelper.GetLocalizedItem("item_common_chemical_desc");
        item.flavorText = LocHelper.GetLocalizedItem("item_common_chemical_flavor");
        item.canActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(s);
        item.mayActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(s);
        item.onActivateSlotItemFunc = (GameItem curItem, GameInventory curInv, SlotMarker marker) =>
        {
            item.Destroy();
            GraphUtils.EmporiumTryAdd(curInv, ElementBuilder.CreateElementCarbonItem());
            GraphUtils.EmporiumTryAdd(curInv, ContainerBuilder.CreateVialContainer(5, "bicardine"));
            GraphUtils.EmporiumTryAdd(curInv, ContainerBuilder.CreateVialContainer(10, "aloxadone"));
        };
        return item;
    }
}