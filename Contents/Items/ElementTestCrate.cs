using ProbablyCargonia.Contents.Helpers;

namespace ProbablyCargonia.Contents.Items;

public class ElementTestCrate:PreBuildChemHelper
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
            //GraphUtils.EmporiumTryAdd(curInv, CreateElementCarbonItem());
            //GraphUtils.EmporiumTryAdd(curInv, CreateTestBicaridineItem());
            //GraphUtils.EmporiumTryAdd(curInv, CreateElementPotassiumItem());
            //GraphUtils.EmporiumTryAdd(curInv, CreateElementNitrogenItem());
            //GraphUtils.EmporiumTryAdd(curInv, CreateElementSiliconItem());
            GraphUtils.EmporiumTryAdd(curInv, ReagentSourceDictionary.CreateOxygenCanItem());
            GameItem highOxygen = ReagentSourceDictionary.CreateOxygenCanItem();
            ReagentHelper.SetReagentGrade(highOxygen, "oxygen_can", 1);
            GraphUtils.EmporiumTryAdd(curInv, highOxygen);
        };
        return item;
    }
    
    // Consumable Item Example
    public static GameItem CreateElementCarbonItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Carbon Bottle";
        WaterHelper.AddLiquid(gameItem, "element_carbon_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
    
    public static GameItem CreateElementSiliconItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Carbon Bottle";
        WaterHelper.AddLiquid(gameItem, "element_silicon_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
    
    public static GameItem CreateElementPotassiumItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Carbon Bottle";
        WaterHelper.AddLiquid(gameItem, "element_potassium_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
    
    public static GameItem CreateElementNitrogenItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Carbon Bottle";
        WaterHelper.AddLiquid(gameItem, "element_nitrogen_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
    
    public static GameItem CreateTestBicaridineItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Bicaridine Bottle";
        WaterHelper.AddLiquid(gameItem, "medicine_bicaridine_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
    
    public static GameItem CreateHighOxygenCan()
    {
        GameItem gameItem = ReagentSourceDictionary.CreateOxygenCanItem();
        gameItem.name = "Oxygen Canister";
        WaterHelper.AddLiquid(gameItem, "medicine_bicaridine_liquid", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
}