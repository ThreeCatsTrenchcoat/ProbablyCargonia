using ProbablyCargonia.Contents.Helpers;

namespace ProbablyCargonia.Contents.Items;

public class ContainerBuilder
{
    public static GameItem CreateVial()
    {
        return CreateVialContainer();
    }
    
    public static GameItem CreateVialContainer(int unit = 0, string identifier = "test")
    {
        //if (!MedicineHelper.longDesc.TryGetValue(identifier, value: out var value)) 
          //  return ;
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Medicine Vial")
            .SetSpriteAndShapeFromMod("ProbablyCargonia", "vial_large")
            .SetValue(MedicineHelper.GetMedicinePrice(unit, identifier));
        item.shortDescription = MedicineHelper.shortDesc[identifier];
        item.longDescription = MedicineHelper.longDesc[identifier];
        AudioHelper.InitGlassVial(item);
        return item;
    }

}