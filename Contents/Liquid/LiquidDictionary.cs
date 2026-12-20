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
    
    public static global::Liquid[] InitLiquids()
    {
        List<global::Liquid> liquids = new List<global::Liquid>();
        //elements and compounds
        liquids.Add(CreateLiquid("element_carbon_liquid", "Carbon", "000000"));//Black
        liquids.Add(CreateLiquid("element_silicon_liquid", "Silicon", "9f99ab"));//Light gray purple blue
        liquids.Add(CreateLiquid("element_nitrogen_liquid", "Nitrogen", "e15353"));//Gregtech Red
        liquids.Add(CreateLiquid("element_potassium_liquid", "Potassium", "f6e08d"));//Yellow for Banana
        liquids.Add(CreateLiquid("element_aluminium_liquid", "Aluminium", "73727b"));//Medium Gray
        liquids.Add(CreateLiquid("element_chlorine_liquid", "Chlorine", "a9de3b"));//Yellow Green
        liquids.Add(CreateLiquid("element_copper_liquid", "Copper", "b13e15"));//Orange Brown
        liquids.Add(CreateLiquid("element_fluorine_liquid", "Fluorine", "c01761"));//Vibrant pink
        liquids.Add(CreateLiquid("element_hydrogen_liquid", "Hydrogen", "e4a4c4"));//Gregtech pink
        liquids.Add(CreateLiquid("element_iodine_liquid", "Iodine", "392f2c"));//Dark Brown
        liquids.Add(CreateLiquid("element_iron_liquid", "Iron", "686669"));//Gray
        liquids.Add(CreateLiquid("element_lithium_liquid", "Lithium", "e4e2da"));//Light Yellow Gray
        liquids.Add(CreateLiquid("element_mercury_liquid", "Mercury", "9c9393"));//Red Gray
        liquids.Add(CreateLiquid("element_phosphorus_liquid", "Phosphorus", "e7c77a"));//Gregtech yellow
        liquids.Add(CreateLiquid("element_radium_liquid", "Radium", "00ff59"));//Bright Green
        liquids.Add(CreateLiquid("element_sodium_liquid", "Sodium", "2d3993"));//Gregtech blue
        liquids.Add(CreateLiquid("element_sulfur_liquid", "Sulfur", "e4cd1e"));//Gregtech Yellow Bright
        liquids.Add(CreateLiquid("element_uranium_liquid", "Uranium", "088a30"));//Dark Green
        liquids.Add(CreateLiquid("element_oxygen_liquid", "Oxygen", "9dfffa"));//Ice Blue
        
        //reagents
        liquids.Add(CreateLiquid("frezon_liquid", "Frezon", "29cfea"));//Sky Blue
        liquids.Add(CreateLiquid("plasma_liquid", "Plasma", "8c29ea"));//Purple
        liquids.Add(CreateLiquid("acetone_liquid", "Acetone", "86438d"));//magenta
        liquids.Add(CreateLiquid("benzene_liquid", "Benzene", "000000"));//Pure black like our lord greg of holy church of benzene intended
        liquids.Add(CreateLiquid("charcoal_liquid", "Charcoal", "302d2e"));//Gray Brown
        liquids.Add(CreateLiquid("fersilicite_liquid", "Fersilicite", "484e4c"));//Green Gray
        liquids.Add(CreateLiquid("hydroxide_liquid", "Hydroxide", "e4edea"));//green white
        liquids.Add(CreateLiquid("lye_liquid", "Lye", "deac8d"));//orange
        liquids.Add(CreateLiquid("blood_liquid", "Blood", "9f0303"));//red
        liquids.Add(CreateLiquid("phenol_liquid", "Phenol", "edd5a5"));//Pale yellow
        liquids.Add(CreateLiquid("sodium_carbonate_liquid", "Sodium Carbonate", "dedbd6"));//yellow white
        liquids.Add(CreateLiquid("sodium_hydroxide_liquid", "Sodium Hydroxide", "ddd2de"));//pink white
        liquids.Add(CreateLiquid("carbon_dioxide_liquid", "Carbon Dioxide", "ddd2de"));//pink white
        
        //medicine
        liquids.Add(CreateLiquid("medicine_aloxadone_liquid", "Aloxadone", "ccffde"));//qing green
        liquids.Add(CreateLiquid("medicine_arithrazine_liquid", "Arithrazine", "8b2b08"));//Brown orange
        liquids.Add(CreateLiquid("medicine_bicaridine_liquid", "Bicaridine", "f19707"));//orange
        liquids.Add(CreateLiquid("medicine_bruizine_liquid", "Bruzine", "9c303a"));//pink red
        liquids.Add(CreateLiquid("medicine_cryoxadone_liquid", "Cryoxadone", "3e90ee"));//blue
        liquids.Add(CreateLiquid("medicine_cryptobiolin_liquid", "Cryptobiolin", "4754b7"));//dark bluei
        liquids.Add(CreateLiquid("medicine_dermaline_liquid", "Dermaline", "4a688b"));//gray blue
        liquids.Add(CreateLiquid("medicine_dexalin_liquid", "Dexalin", "393565"));//night blue
        liquids.Add(CreateLiquid("medicine_dexalin_plus_liquid", "Dexalin Plus", "4b80bc"));//bright blue
        liquids.Add(CreateLiquid("medicine_diphenhydramine_liquid", "Diphenhydramine", "2c998f"));//cyan
        liquids.Add(CreateLiquid("medicine_diphenylmethylamine_liquid", "Diphenylmethylamine", "ebdfb3"));//pale yellow
        liquids.Add(CreateLiquid("medicine_doxarubixadone_liquid", "Doxarubixadone", "adf06a"));//green
        liquids.Add(CreateLiquid("medicine_dylovene_liquid", "Dylovene", "5241b2"));//purple
        liquids.Add(CreateLiquid("medicine_epinephrine_liquid", "Epinephrine", "a3fcf5"));//Blue? for some reason
        liquids.Add(CreateLiquid("medicine_ethloxyephedrine_liquid", "Ethloxyephedrine", "e5e3ee"));//pale purple
        liquids.Add(CreateLiquid("medicine_ethylredoxrazine_liquid", "Ethylredoxrazine", "66e88c"));//lime green
        liquids.Add(CreateLiquid("medicine_haloperidol_liquid", "Haloperidol", "78f686"));//pale green
        liquids.Add(CreateLiquid("medicine_hyronalin_liquid", "Hyronalin", "16dab7"));//cyan
        liquids.Add(CreateLiquid("medicine_inaprovaline_liquid", "Inaprovaline", "e56868"));//red pink
        liquids.Add(CreateLiquid("medicine_insuzine_liquid", "Insuzine", "a387b0"));//light purple
        liquids.Add(CreateLiquid("medicine_ipecac_liquid", "Ipecac", "9e938b"));//pale brown
        liquids.Add(CreateLiquid("medicine_kelotane_liquid", "Kelotane", "f77e2d"));//orange
        liquids.Add(CreateLiquid("medicine_lacerinol_liquid", "Lacerinol", "5a6c68"));//gray cyan
        liquids.Add(CreateLiquid("medicine_leporazine_liquid", "Leporazine", "f17193"));//bubblegum pink
        liquids.Add(CreateLiquid("medicine_lipozine_liquid", "Lipozine", "31a9ea"));//blue
        liquids.Add(CreateLiquid("medicine_mannitol_liquid", "Mannitol", "c6bedf"));//pale light purple
        liquids.Add(CreateLiquid("medicine_necrosol_liquid", "Necrosol", "a8b7bd"));//pale blue gray
        liquids.Add(CreateLiquid("medicine_oculine_liquid", "Oculine", "63606d"));//medium purple gray
        liquids.Add(CreateLiquid("medicine_omnizine_liquid", "Omnizine", "ffffff"));//Idk how to make rainbow liquid :V so its gonna be white
        liquids.Add(CreateLiquid("medicine_opporozidone_liquid", "Opporozidone", "7f9859"));//zombie green
        liquids.Add(CreateLiquid("medicine_phalanximine_liquid", "Phanlaximine", "8cad91"));//gray green
        liquids.Add(CreateLiquid("medicine_potassium_iodide_liquid", "Potassium Iodide", "c2c0ba"));//gray yellow
        liquids.Add(CreateLiquid("medicine_psicodine_liquid", "Psicodine", "2adcad"));//mermaid blue uwu
        liquids.Add(CreateLiquid("medicine_puncturase_liquid", "Puncturase", "cbac36"));//yellow i guess
        liquids.Add(CreateLiquid("medicine_pyrazine_liquid", "Pyrazine", "f0853b"));//orange
        liquids.Add(CreateLiquid("medicine_siderlac_liquid", "Siderlac", "f1b98d"));//cream
        liquids.Add(CreateLiquid("medicine_sigynate_liquid", "Sigynate", "d6456c"));//pink
        liquids.Add(CreateLiquid("medicine_stellibinin_liquid", "Stellbinin", "4d49aa"));//blue purple
        liquids.Add(CreateLiquid("medicine_synaptizine_liquid", "Synaptizine", "ffbf00"));//yellow
        liquids.Add(CreateLiquid("medicine_tranexamic_acid_liquid", "Tranexamic Acid", "ffbf00"));//gray pink
        liquids.Add(CreateLiquid("medicine_tricordrazine_liquid", "Tricordrazine", "4fb9f4"));//sky blue
        liquids.Add(CreateLiquid("medicine_ultravasculine_liquid", "Ultravasculine", "8a3361"));//purple
        //toxin
        
        
        //narcotics
        
        
        //misc
        
        //cleaners
        
        //plants
        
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