using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProbablyCargonia.Contents.Liquid;

public class LiquidDictionary
{
    private static global::Liquid CreateLiquid(
        string pIdentifier,
        string pName,
        string pColor,
        int pColorMulti = 1,
        int pBaseMaxPurityFromMachine = 12,
        int pBasePurifierRemoveAmount = 4000,
        int pAddict = 0,
        int pEuphoria = 0,
        int pLethality = 0,
        int pBoilingPoint = 100,
        int pSize = 5,
        bool pEvap = true
        )
    {
        global::Liquid liquid = new global::Liquid();
        
        liquid.identifier = pIdentifier;
        liquid.displayName = pName;
        liquid.color = pColor;
        liquid.colorMultiplier = pColorMulti;
        liquid.baseMaxPurityFromMachine = pBaseMaxPurityFromMachine;
        liquid.basePurifierRemoveAmount = pBasePurifierRemoveAmount;
        liquid.part = "PART_" + pIdentifier;
        liquid.currentPart = "CURRENT_PART_" + pIdentifier;
        liquid.addictiveness = pAddict;
        liquid.euphoria = pEuphoria;
        liquid.lethality = pLethality;
        liquid.boilingPoint = pBoilingPoint;
        liquid.particleSize = pSize;
        liquid.isEvaporative = pEvap;

        return liquid;
    }
    
    public static global::Liquid[] InitLiquidElement()
    {
        List<global::Liquid> liquids = new List<global::Liquid>();
        liquids.Add(CreateLiquid("element_carbon_liquid", "Carbon", "000000"));//Black
        liquids.Add(CreateLiquid("element_silicon_liquid", "Silicon", "9f99ab"));//Light gray purple blue
        liquids.Add(CreateLiquid("element_nitrogen_liquid", "Nitrogen", "e4a1c4"));//Gregtech Pink
        liquids.Add(CreateLiquid("element_potassium_liquid", "Potassium", "f6e08d"));//Yellow for Banana
        
        global::Liquid[] result = liquids.ToArray();
        
        return result;
    }
    
    public static global::Liquid[] InitLiquidMedicine()
    { 
        List<global::Liquid> liquids = new List<global::Liquid>();
        liquids.Add(CreateLiquid("medicine_bicaridine_liquid", "Bicaridine", "f19707"));//orange
        liquids.Add(CreateLiquid("medicine_dylovene_liquid", "Dylovene", "5241b2"));//orange
        
        global::Liquid[] result = liquids.ToArray();
        
        return result;
    }

    public static void RegisterLiquid(global::Liquid liquid)
    {
        if (global::Liquid.Liquids.Contains(liquid) || global::Liquid.LiquidDict.ContainsKey(liquid.identifier))
        { 
            return;
        }
        global::Liquid.Liquids.Add(liquid);
        global::Liquid.LiquidDict[liquid.identifier] = liquid;
    }
}