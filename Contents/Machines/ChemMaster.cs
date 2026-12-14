namespace ProbablyCargonia.Contents.Machines;

public class ChemMaster
{
    public const string CHEM_MASTER_TAGE = "CHEM_MASTER_TAG";
    public const int BASE_POWER_USAGE = 8;

   /* public static GameItem CreatePurpleBloodSynthesizer()
    {
        (PixelWindow itemWindow, 
            GameSlotInventory batterySlot, 
            GameGridInventory moduleGrid, 
            GameGridInventory inputGrid, 
            GameGridInventory outputGrid, 
            GameSlotInventory noteSlot) = 
                CreateMachineInventoryWindow();
        inputGrid.mayInventoryAddItemFunc = (item, _) =>
        {
            if (GeneralHelper.IsItemOwned(item) == false) return false;
            return item.IsGameItemType(TypeHelper.CHEMICAL_SUPPLIES);
        };
        
        outputGrid.mayInventoryAddItemFunc = (item, _) => item.itemTypes = "Medicine";);

        noteSlot.mayInventoryAddItemFunc = (item, _) => item.identifier.Equals("postit");
        noteSlot.SetBackgroundFadeSprite("Items/items_tool", "postit");
    }*/
}