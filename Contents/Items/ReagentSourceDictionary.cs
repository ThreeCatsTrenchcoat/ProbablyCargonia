using ProbablyCargonia.Contents.Helpers;

namespace ProbablyCargonia.Contents.Items;

public class ReagentSourceDictionary
{
    //raw ore
    public static GameItem CreateCopperOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "copper_ore");;
        item.name = "Copper Ore";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateLithiumOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "lithium_ore");;
        item.name = "Lithium Ore";
        item.shortDescription = "White gold.";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateCinnabarOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "cinnabar_ore");;
        item.name = "Cinnabar Ore";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreatePhosphateOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "phosphate_ore");;
        item.name = "Phosphate Rock";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreatePotashOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "potash_ore");;
        item.name = "Potash Rock";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateSulfurOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "sulfur_ore");;
        item.name = "Sulfur Ore";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType("BASIC_MATERIAL");
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateSphaleriteOreItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "sphalerite_ore");;
        item.name = "Sphalerite Ore";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 15L;
        item.EnableTag("ORE_TAG");
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    //refined ore
    public static GameItem CreateCopperIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "copper_ingot");;
        item.name = "Copper Ingot";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateLithiumIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "lithium_ingot");;
        item.name = "Lithium Ingot";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateZincIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "zinc_ingot");;
        item.name = "Zinc Ingot";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateUraniumIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "uranium_ingot");;
        item.name = "Uranium Ingot";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateCharcoalIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "charcoal_ingot");;
        item.name = "Charcoal Sticks";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 40L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateSulfurIngotItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "sulfur_ingot");;
        item.name = "Sulfur Sticks";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateCinnabarDustItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "cinnabar_dust");;
        item.name = "Cinnabar Dust";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreatePhosphateDustItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "phosphate_dust");;
        item.name = "Phosphate Dust";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreatePotashDustItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "potash_dust");;
        item.name = "Potash Dust";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateCharcoalDustItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "charcoal_dust");;
        item.name = "Charcoal Dust";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 40L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateAshItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "ash_dust");;
        item.name = "Ash";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.JUNK);
        item.unitValue = 7L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    public static GameItem CreateRadiumDustItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "radium_dust");;
        item.name = "Radium Dust";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.unitValue = 50L;
        IngotPurityHelper.InitIngotItem(item);
        AudioHelper.InitSolidMetal(item);
        return item;
    }
    //gas 
    //grade impact sprite
    public static GameItem CreateOxygenCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "oxygen_can_high");;
        item.name = "Oxygen Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        ChemicalHelper.InitChemItem(item);
        ReagentHelper.SetChemContent(item, ReagentHelper.reagentDatas["oxygen_can"].SetRandomImpurity(0));
        AudioHelper.InitGlassVial(item);
        return item;
    }
    /*public static GameItem CreateNitrogenCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "nitrogen_can_high");;
        item.name = "Nitrogen Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        AudioHelper.InitGlassVial(item);
        return item;
    }
    public static GameItem CreateHydrogenCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "hydrogen_can_high");;
        item.name = "Hydrogen Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        AudioHelper.InitGlassVial(item);
        return item;
    }
    public static GameItem CreatePlasmaCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "plasma_can_high");;
        item.name = "Plasma Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        AudioHelper.InitGlassVial(item);
        return item;
    }
    public static GameItem CreateChlorineCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "chlorine_can_high");;
        item.name = "Chlorine Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        AudioHelper.InitGlassVial(item);
        return item;
    }
    public static GameItem CreateFlourineCanItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "flourine_can_high");;
        item.name = "Flourine Canister";
        item.shortDescription = "";
        item.flavorText = ".";
        item.SetGameItemType(TypeHelper.MATERIAL);
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.EnableTag("HIGH_GRADE_TAG");
        item.unitValue = 50L;
        AudioHelper.InitGlassVial(item);
        return item;
    }*/

    
}