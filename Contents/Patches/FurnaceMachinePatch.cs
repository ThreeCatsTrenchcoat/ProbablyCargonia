using System.Collections.Generic;
using UnityEngine;

namespace ProbablyCargonia.Contents.Patches;
using HarmonyLib;

[HarmonyPatch(typeof(MachineFurnace), nameof(MachineFurnace.Furnace))]
public static class FurnaceMachinePatch
{
    private static List<FurnaceRecipe> furnaceRecipes = new List<FurnaceRecipe>();
    public class FurnaceRecipe()
    {
        public string input { set; get; }
        public string output { set; get; }
        public int inputCount { set; get; }
        public int outputCount { set; get; }
        
    }

    public static void InitFurnaceRecipes()
    {
        furnaceRecipes.Add(new FurnaceRecipe//copper ingot
        {
            input = "copper_ore",
            output = "copper_ingot",
            inputCount = 2,
            outputCount = 1,
        });
        furnaceRecipes.Add(new FurnaceRecipe//lithium ingot
        {
            input = "lithium_ore",
            output = "lithium_ingot",
            inputCount = 2,
            outputCount = 1,
        });
    }
    
    [HarmonyPostfix]
    public static void Postfix(GameItem __result)
    {
        GameItem furnace = __result;
        var og = furnace.onCycleEndSlotItemFunc;
        Debug.Log("Furnace Postfix called!" + furnace.identifier);
        Debug.Log(furnace.name);
        furnace.onCycleEndSlotItemFunc += (item, inventory, slot) =>
        {
            
        };
    }
}
