namespace ProbablyCargonia.Contents.Items;

public class ElementBuilder:PreBuildChemHelper
{
    // Consumable Item Example
    public static GameItem CreateElementCarbonItem()
    {
        GameItem gameItem = DirectoryMaster.Item("med_bottle_small_pink");
        gameItem.name = "Carbon Bottle";
        WaterHelper.AddLiquid(gameItem, "element_carbon", 150000);
        AudioHelper.InitPlasticContainer(gameItem);
        SetImpurity(gameItem, 0, 0);
        return gameItem;
    }
}