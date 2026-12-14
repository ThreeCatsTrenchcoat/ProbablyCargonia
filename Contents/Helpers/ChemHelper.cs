using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProbablyCargonia.Contents.Helpers;

public static class ChemHelper
{
    //Given a bottle with 3 Chems in it, 2 of them mix into A
    //Theres recipe for A, B, C Chem output in Mixer
    //How to efficiently determine to mix to Chem A using inputs

   /* private static Dictionary<string, Recipe> MixerRecipes
    {
        {"dylovene", new Recipe{}}
    };*/
    //Reaction code
    private static List<Recipe> MixerRecipes = new List<Recipe>();
    
    class Recipe
    {
        public Dictionary<string, int> outputsToAmount = new Dictionary<string, int>();
        public Dictionary<string, int> reagentsToAmount = new Dictionary<string, int>();

        public bool HasReagents(HashSet<string> inputs)
        {
            foreach (KeyValuePair<string, int> reagent in reagentsToAmount)
            {
                if (!inputs.Contains(reagent.Key))
                    return false;
            }
            Debug.Log("Has Reagent Check");
            return true;
        }

        public int CalcRatio(Dictionary<string, int> inputs)
        {
            int[] results = new int[reagentsToAmount.Count];
            int i = 0;
            //divde each ratio with each corresponding input.
            //Then multiply the outputRatio with the smallest result out of the set
            //Then reduce each of the input liquid by their ratio*recipeCount
            //Oh my gosh im so bad at math
            foreach (KeyValuePair<string, int> reagent in reagentsToAmount)
            {
                inputs.TryGetValue(reagent.Key, out int amount);
                results[i] = amount/reagent.Value;
                i++;
            }
            Debug.Log("Ratio Check");
            return results.Min();
        }
    }

    public static void InitMixerRecipes()
    {
        MixerRecipes.Add(new Recipe
        {
            reagentsToAmount =
            {
                {"element_silicon_liquid", 1},
                {"element_nitrogen_liquid", 1},
                {"element_potassium_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_dylovene_liquid", 3},
            }
        });
    }
    
    public static Dictionary<string, int> MixReaction(Dictionary<string, int> inputsToAmount)
    {
        Recipe chosenRecipe = new Recipe();
        var available = new HashSet<string>(
            inputsToAmount.Keys, StringComparer.Ordinal
        );

        foreach (Recipe recipe in MixerRecipes)
        {
            if (recipe.HasReagents(available))
            {
                chosenRecipe = recipe;
                break;
            }
        }

        if (chosenRecipe.outputsToAmount.Count == 0)
        {
            return inputsToAmount;
        }

        //clones input
        Dictionary<string, int> outputsToAmount =
            new Dictionary<string, int>(inputsToAmount);
        //get how many time make recipe
        var multi = chosenRecipe.CalcRatio(inputsToAmount);
        //add output
        foreach (KeyValuePair<string, int> output in chosenRecipe.outputsToAmount)
        {
            outputsToAmount[output.Key] = output.Value*multi;
        }
        //remove consumed ingredients
        //if making plasma just make it eat 1 plasma output 1 plasma we chillin
        foreach (KeyValuePair<string, int> reagent in chosenRecipe.reagentsToAmount)
        {
            outputsToAmount[reagent.Key] =
                (inputsToAmount.GetValueOrDefault(reagent.Key, 0))
                - reagent.Value * multi;
        }

        return outputsToAmount;
    }
    
    public static Dictionary<string, int> GetLiquids(GameItem container)
    {
        Dictionary<string, int> results = new Dictionary<string, int>();
        //Don't loop for empty containers
        Debug.Log(WaterHelper.GetTotalVolume(container));
        if (WaterHelper.GetTotalVolume(container) == 0 )
        {
            return results;
        }
        
        List<global::Liquid> liquids = global::Liquid.Liquids;
        foreach (global::Liquid liquid in liquids)
        {
            int amount = container.GetTagReadonly(liquid.currentPart).GetInt();
            if (amount > 0)
            {
                Debug.Log(container.GetTagReadonly(liquid.currentPart).GetInt());
                results.Add(liquid.identifier, amount); 
            }
        }
    
        return results;
    }

    public static void SetLiquids(GameItem container, Dictionary<string, int> liquidsToAmount)
    {
        WineHelper.DrainBottle(container);
        foreach (KeyValuePair<string, int> liquid in liquidsToAmount)
        {
            Debug.Log(liquid.Key);
            WaterHelper.AddLiquid(container, liquid.Key, liquid.Value);
        }
    }
}