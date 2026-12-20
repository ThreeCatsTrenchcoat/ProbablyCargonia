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
        //compounds
        //medicine
        MixerRecipes.Add(new Recipe//aloxadone
        {
            reagentsToAmount =
            {
                {"medicine_cryoxadone_liquid", 2},
                {"aloe_liquid", 1},
                {"medicine_leporazine_liquid", 2}
            },
            outputsToAmount =
            {
                {"medicine_aloxadone_liquid", 4},
            }
        });
        MixerRecipes.Add(new Recipe//arithrazine
        {
            reagentsToAmount =
            {
                {"medicine_hyronalin_liquid", 1},
                {"element_hydrogen_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_arithrazine_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//bicaridine
        {
            reagentsToAmount =
            {
                {"medicine_inaprovaline_liquid", 1},
                {"element_carbon_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_bicaridine_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//cryoxadone
        {
            reagentsToAmount =
            {
                {"medicine_dexalin_liquid", 1},
                {"liquid_water", 1},
                {"element_oxygen_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_cryoxadone_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//cryptobiolin
        {
            reagentsToAmount =
            {
                {"element_potassium_liquid", 1},
                {"element_oxygen_liquid", 1},
                {"liquid_sugar", 1}
            },
            outputsToAmount =
            {
                {"medicine_cryptobiolin_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//dermaline
        {
            reagentsToAmount =
            {
                {"medicine_kelotane_liquid", 1},
                {"element_oxygen_liquid", 1},
                {"element_phosphorus_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_dermaline_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//dexalin
        {
            reagentsToAmount =
            {
                {"element_oxygen_liquid", 2},
                {"plasma_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_dexalin_liquid", 3},
                {"plasma_liquid", 1},
            }
        });
        MixerRecipes.Add(new Recipe//dex plus
        {
            reagentsToAmount =
            {
                {"medicine_dexalin_liquid", 1},
                {"element_carbon_liquid", 1},
                {"element_iron_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_dexalin_plus_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//diphenhydramine
        {
            reagentsToAmount =
            {
                {"diethylamine_liquid", 1},
                {"liquid_fat", 1},
                {"salt_liquid", 1},
                {"element_carbon_liquid", 1},
                {"liquid_alcohol", 1}
            },
            outputsToAmount =
            {
                {"medicine_diphenhydramine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//diphenylmethylamine
        {
            reagentsToAmount =
            {
                {"medicine_diphenylmethylamine_liquid", 1},
                {"sodium_carbonate_liquid", 1},
                {"liquid_caffine", 1}
            },
            outputsToAmount =
            {
                {"medicine_diphenylmethylamine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//doxarubixadone
        {
            reagentsToAmount =
            {
                {"medicine_cryoxadone_liquid", 1},
                {"unstable_mutagen_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_doxarubixadone_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//Dylovene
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
        MixerRecipes.Add(new Recipe//Epinephrine
        {
            reagentsToAmount =
            {
                {"phenol_liquid", 1},
                {"acetone_liquid", 1},
                {"element_chlorine_liquid", 1},
                {"hydroxide_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_epinephrine_liquid", 4},
            }
        });
        MixerRecipes.Add(new Recipe//ethyloxyephedrine
        {
            reagentsToAmount =
            {
                {"narco_desoxyephedrine_liquid", 1},
                {"medicine_stellibinin_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_ethyloxyephedrine_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//ethylredoxrazine
        {
            reagentsToAmount =
            {
                {"element_oxygen_liquid", 1},
                {"element_carbon_liquid", 1},
                {"medicine_dylovene_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_ethylredoxrazine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//haloperidol
        {
            reagentsToAmount =
            {
                {"element_aluminium_liquid", 1},
                {"element_chlorine_liquid", 1},
                {"element_fluorine_liquid", 1},
                {"liquid_fat", 1},
                {"medicine_potassium_iodide_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_haloperidol_liquid", 5},
            }
        });
        MixerRecipes.Add(new Recipe//hyronalin
        {
            reagentsToAmount =
            {
                {"element_radium_liquid", 1},
                {"medicine_dylovene_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_hyronalin_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//Inaprovalin
        {
            reagentsToAmount =
            {
                {"element_oxygen_liquid", 1},
                {"element_carbon_liquid", 1},
                {"liquid_sugar", 1}
            },
            outputsToAmount =
            {
                {"medicine_inaprovaline_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//dylovene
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
        MixerRecipes.Add(new Recipe//Insuzine
        {
            reagentsToAmount =
            {
                {"element_silicon_liquid", 1},
                {"medicine_leporazine_liquid", 1},
                {"medicine_kelotane_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_insuzine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//Ipecac
        {
            reagentsToAmount =
            {
                {"element_potassium_liquid", 1},
                {"element_nitrogen_liquid", 1},
                {"ammonia_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_ipecac_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//kelotane
        {
            reagentsToAmount =
            {
                {"element_silicon_liquid", 1},
                {"element_carbon_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_kelotane_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//Lacerinol
        {
            reagentsToAmount =
            {
                {"benzene_liquid", 1},
                {"medicine_bicaridine_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_lacerinol_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//Leporazine
        {
            reagentsToAmount =
            {
                {"element_copper_liquid", 1},
                {"plasma_liquid", 1},
                {"fersilicite_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_leporazine_liquid", 2},
                {"plasma_liquid", 1}
            }
        });
        MixerRecipes.Add(new Recipe//Lipozine
        {
            reagentsToAmount =
            {
                {"salt_liquid", 1},
                {"liquid_alcohol", 1},
                {"element_radium_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_lipozine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//mannitol
        {
            reagentsToAmount =
            {
                {"element_hydrogen_liquid", 1},
                {"liquid_water", 1},
                {"liquid_sugar", 1}
            },
            outputsToAmount =
            {
                {"medicine_mannitol_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//necrosol
        {
            reagentsToAmount =
            {
                {"blood_liquid", 3},
                {"medicine_omnizine_liquid", 1},
                {"medicine_cryoxadone_liquid", 2}
            },
            outputsToAmount =
            {
                {"medicine_necrosol_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//oculine
        {
            reagentsToAmount =
            {
                {"salt_liquid", 1},
                {"blood_liquid", 1},
                {"hydroxide_liquid", 2}
            },
            outputsToAmount =
            {
                {"medicine_oculine_liquid", 4},
            }
        });
        MixerRecipes.Add(new Recipe//opporozidone
        {
            reagentsToAmount =
            {
                {"toxin_carpotoxin_liquid", 1},
                {"plasma_liquid", 2},
                {"acetone_liquid", 1},
                {"medicine_doxarubixadone_liquid", 1},
                {"medicine_siderlac_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_opporozidone_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//phalanximine
        {
            reagentsToAmount =
            {
                {"medicine_hyronalin_liquid", 1},
                {"liquid_alcohol", 1},
                {"unstable_mutagen_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_phanlaximine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//potassium iodide
        {
            reagentsToAmount =
            {
                {"element_iodine_liquid", 1},
                {"element_potassium_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_potassium_iodide_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//psicodine
        {
            reagentsToAmount =
            {
                {"medicine_mannitol_liquid", 2},
                {"narco_impedrezene_liquid", 1},
                {"liquid_water", 2}
            },
            outputsToAmount =
            {
                {"medicine_psicodine_liquid", 4},
            }
        });
        MixerRecipes.Add(new Recipe//puncturase
        {
            reagentsToAmount =
            {
                {"hydroxide_liquid", 1},
                {"medicine_bicaridine_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_puncturase_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//pyrazine
        {
            reagentsToAmount =
            {
                {"element_carbon_liquid", 1},
                {"medicine_dermaline_liquid", 1},
                {"medicine_leporazine_liquid", 1}
            },
            outputsToAmount =
            {
                {"medicine_pyrazine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//siderlac
        {
            reagentsToAmount =
            {
                {"aloe_liquid", 1},
                {"medicine_stellibinin_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_siderlac_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//sigynate
        {
            reagentsToAmount =
            {
                {"sodium_carbonate_liquid", 1},
                {"sodium_hydroxide_liquid", 1},
                {"medicine_kelotane_liquid", 1},
                {"liquid_water", 1},
                {"liquid_sugar", 1}
            },
            outputsToAmount =
            {
                {"medicine_sigynate_liquid", 4},
            }
        });
        MixerRecipes.Add(new Recipe//Synaptizine
        {
            reagentsToAmount =
            {
                {"element_lithium_liquid", 1},
                {"liquid_sugar", 1},
                {"liquid_water", 1}
            },
            outputsToAmount =
            {
                {"medicine_synaptizine_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//Tranexamic Acid
        {
            reagentsToAmount =
            {
                {"medicine_inaprovaline_liquid", 1},
                {"sulfuric_acid_liquid", 1},
                {"liquid_sugar", 1}
            },
            outputsToAmount =
            {
                {"medicine_tranexamic_acid_liquid", 3},
            }
        });
        MixerRecipes.Add(new Recipe//Tricordrazine
        {
            reagentsToAmount =
            {
                {"medicine_inaprovaline_liquid", 1},
                {"medicine_dylovene_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_tricordrazine_liquid", 2},
            }
        });
        MixerRecipes.Add(new Recipe//ultravasculine
        {
            reagentsToAmount =
            {
                {"toxin_histamine_liquid", 2},
                {"plasma_liquid", 1},
            },
            outputsToAmount =
            {
                {"medicine_ultravasculine_liquid", 2},
                {"plasma_liquid", 1}
            }
        });
        //toxin
        
        //narco
        
        //misc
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
            inputsToAmount.TryGetValue(output.Key, out int amount);
            outputsToAmount[output.Key] = amount + output.Value*multi;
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