using System;
using System.Collections.Generic;
using ProbablyCargonia.Contents.Helpers;
using ProbablyCargonia.Contents.Items;
using ProbablyCargonia.Contents.Liquid;
using ProbablyCargonia.Contents.Machines;

namespace ProbablyCargonia
{
    public class ProbablyCargonia : IMod
    {
        private ModLog log;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            log.Log("Learner Mod initializing...");

            // Init Items into the modded item directory
            ModHook.OnModItemDirectoryInit += (ModItemDirectory modItemDirectory) =>
            {
                modItemDirectory.Add("element_test_crate", ElementTestCrate.CreateElementCrate);
                //containers
                modItemDirectory.Add("vial_large",  () => ContainerBuilder.CreateVialContainer());
                
                //meds
                //pills
                modItemDirectory.Add("medicine_arithrazine", MedicineDictionary.CreateArithrazineItem);
                modItemDirectory.Add("medicine_cryoxadone", MedicineDictionary.CreateCryoxadoneItem);
                modItemDirectory.Add("medicine_cryptobiolin", MedicineDictionary.CreateCryptobiolinItem);
                modItemDirectory.Add("medicine_dexalin", MedicineDictionary.CreateDexalinItem);
                modItemDirectory.Add("medicine_dexalin_plus", MedicineDictionary.CreateDexalinPlusItem);
                modItemDirectory.Add("medicine_diphenhydramine", MedicineDictionary.CreateDiphenhydramineItem);
                modItemDirectory.Add("medicine_diphenylmethylamine", MedicineDictionary.CreateDiphenylmethylamineItem);
                modItemDirectory.Add("medicine_mannitol", MedicineDictionary.CreateMannitolItem);
                modItemDirectory.Add("medicine_potassium_iodide", MedicineDictionary.CreatePotassiumIodideItem);
                modItemDirectory.Add("medicine_psicodine", MedicineDictionary.CreatePsicodineItem);
                modItemDirectory.Add("medicine_haloperidol", MedicineDictionary.CreateHaloperidolItem);
                //pillbox
                modItemDirectory.Add("medicine_arithrazine_box", MedicineDictionary.CreateArithrazineBoxItem);
                modItemDirectory.Add("medicine_cryoxadone_box", MedicineDictionary.CreateCryoxadoneBoxItem);
                modItemDirectory.Add("medicine_cryptobiolin_box", MedicineDictionary.CreateCryptobiolinBoxItem);
                modItemDirectory.Add("medicine_dexalin_box", MedicineDictionary.CreateDexalinBoxItem);
                modItemDirectory.Add("medicine_dexalin_plus_box", MedicineDictionary.CreateDexalinPlusBoxItem);
                modItemDirectory.Add("medicine_diphenhydramine_box", MedicineDictionary.CreateDiphenhydramineBoxItem);
                modItemDirectory.Add("medicine_diphenylmethylamine_box", MedicineDictionary.CreateDiphenylmethylamineBoxItem);
                modItemDirectory.Add("medicine_mannitol_box", MedicineDictionary.CreateMannitolBoxItem);
                modItemDirectory.Add("medicine_potassium_iodide_box", MedicineDictionary.CreatePotassiumIodideBoxItem);
                modItemDirectory.Add("medicine_psicodine_box", MedicineDictionary.CreatePsicodineBoxItem);
                modItemDirectory.Add("medicine_haloperidol_box", MedicineDictionary.CreateHaloperidolBoxItem);
                //syrup
                modItemDirectory.Add("medicine_bruizine", MedicineDictionary.CreateBruizineItem);
                modItemDirectory.Add("medicine_siderlac", MedicineDictionary.CreateSiderlacItem);
                modItemDirectory.Add("medicine_sigynate", MedicineDictionary.CreateSigynateItem);
                modItemDirectory.Add("medicine_ethylredoxrazine", MedicineDictionary.CreateEthylredoxrazineItem);
                modItemDirectory.Add("medicine_lipozine", MedicineDictionary.CreateLipozineItem);
                modItemDirectory.Add("medicine_stellibinin", MedicineDictionary.CreateStellibininItem);
                //syrup box
                modItemDirectory.Add("medicine_bruizine_box", MedicineDictionary.CreateBruizineBoxItem);
                modItemDirectory.Add("medicine_siderlac_box", MedicineDictionary.CreateSiderlacBoxItem);
                modItemDirectory.Add("medicine_sigynate_box", MedicineDictionary.CreateSigynateBoxItem);
                modItemDirectory.Add("medicine_ethylredoxrazine_box", MedicineDictionary.CreateEthylredoxrazineBoxItem);
                modItemDirectory.Add("medicine_lipozine_box", MedicineDictionary.CreateLipozineBoxItem);
                modItemDirectory.Add("medicine_stellibinin_box", MedicineDictionary.CreateStellibininBoxItem);
                //ointment
                modItemDirectory.Add("medicine_aloxadone", MedicineDictionary.CreateAloxadoneItem);
                modItemDirectory.Add("medicine_dermaline", MedicineDictionary.CreateDermalineItem);
                modItemDirectory.Add("medicine_kelotane", MedicineDictionary.CreateKelotaneItem);
                modItemDirectory.Add("medicine_lacerinol", MedicineDictionary.CreateLacerinolItem);
                modItemDirectory.Add("medicine_puncturase", MedicineDictionary.CreatePuncturaseItem);
                //ointment small
                modItemDirectory.Add("medicine_aloxadone_small", MedicineDictionary.CreateAloxadoneSmallItem);
                modItemDirectory.Add("medicine_dermaline_small", MedicineDictionary.CreateDermalineSmallItem);
                modItemDirectory.Add("medicine_kelotane_small", MedicineDictionary.CreateKelotaneSmallItem);
                modItemDirectory.Add("medicine_lacerinol_small", MedicineDictionary.CreateLacerinolSmallItem);
                modItemDirectory.Add("medicine_puncturase_small", MedicineDictionary.CreatePuncturaseSmallItem);
                //oxy injector
                modItemDirectory.Add("medicine_inaprovaline", MedicineDictionary.CreateInaprovalineItem);
                modItemDirectory.Add("medicine_pyrazine", MedicineDictionary.CreatePyrazineItem);
                modItemDirectory.Add("medicine_synaptizine", MedicineDictionary.CreateSynaptizineItem);
                modItemDirectory.Add("medicine_ultravasculine", MedicineDictionary.CreateUltravasculineItem);
                //oxy injector box
                modItemDirectory.Add("medicine_inaprovaline_box", MedicineDictionary.CreateInaprovalineBoxItem);
                modItemDirectory.Add("medicine_pyrazine_box", MedicineDictionary.CreatePyrazineBoxItem);
                modItemDirectory.Add("medicine_synaptizine_box", MedicineDictionary.CreateSynaptizineBoxItem);
                modItemDirectory.Add("medicine_ultravasculine_box", MedicineDictionary.CreateUltravasculineBoxItem);
                //injector
                modItemDirectory.Add("medicine_bicaridine", MedicineDictionary.CreateBicaridineItem);
                modItemDirectory.Add("medicine_doxarubixadone", MedicineDictionary.CreateDoxarubixadoneItem);
                modItemDirectory.Add("medicine_epinephrine", MedicineDictionary.CreateEpinephrineItem);
                modItemDirectory.Add("medicine_leporazine", MedicineDictionary.CreateLeporazineItem);
                modItemDirectory.Add("medicine_omnizine", MedicineDictionary.CreateOmnizineItem);
                //spray
                modItemDirectory.Add("medicine_oculine", MedicineDictionary.CreateOculineItem);
                modItemDirectory.Add("medicine_opporozidone", MedicineDictionary.CreateOpporozidoneItem);
                modItemDirectory.Add("medicine_insuzine", MedicineDictionary.CreateInsuzineItem);
                modItemDirectory.Add("medicine_necrosol", MedicineDictionary.CreateNecrosolItem);
                modItemDirectory.Add("medicine_phanlanximine", MedicineDictionary.CreatePhalanximineItem);
                //spray box
                modItemDirectory.Add("medicine_oculine_box", MedicineDictionary.CreateOculineBoxItem);
                modItemDirectory.Add("medicine_opporozidone_box", MedicineDictionary.CreateOpporozidoneBoxItem);
                modItemDirectory.Add("medicine_insuzine_box", MedicineDictionary.CreateInsuzineBoxItem);
                modItemDirectory.Add("medicine_necrosol_box", MedicineDictionary.CreateNecrosolBoxItem);
                modItemDirectory.Add("medicine_phanlanximine_box", MedicineDictionary.CreatePhalanximineBoxItem);
                //vial
                modItemDirectory.Add("medicine_dylovene", MedicineDictionary.CreateDyloveneItem);
                modItemDirectory.Add("medicine_ethyloxyepherine", MedicineDictionary.CreateEthyloxyephedrineItem);
                modItemDirectory.Add("medicine_hyronalin", MedicineDictionary.CreateHyronalinItem);
                modItemDirectory.Add("medicine_ipecac", MedicineDictionary.CreateIpecacItem);
                modItemDirectory.Add("medicine_tranexamic_acid", MedicineDictionary.CreateTranexamicAcidItem);
                modItemDirectory.Add("medicine_tricordrazine", MedicineDictionary.CreateTricordrazineItem);
                //vial box
                modItemDirectory.Add("medicine_dylovene_box", MedicineDictionary.CreateDyloveneBoxItem);
                modItemDirectory.Add("medicine_ethyloxyepherine_box", MedicineDictionary.CreateEthyloxyephedrineBoxItem);
                modItemDirectory.Add("medicine_hyronalin_box", MedicineDictionary.CreateHyronalinBoxItem);
                modItemDirectory.Add("medicine_ipecac_box", MedicineDictionary.CreateIpecacBoxItem);
                modItemDirectory.Add("medicine_tranexamic_acid_box", MedicineDictionary.CreateTranexamicAcidBoxItem);
                modItemDirectory.Add("medicine_tricordrazine_box", MedicineDictionary.CreateTricordrazineBoxItem);
                
                //toxins
                
                //misc
                
                //reagent items
                //ore
                modItemDirectory.Add("copper_ore", ReagentSourceDictionary.CreateOxygenCanItem);
                //ingot/dust
                modItemDirectory.Add("copper_ingot", ReagentSourceDictionary.CreateCopperIngotItem);
                //gas can
                modItemDirectory.Add("oxygen_can", ReagentSourceDictionary.CreateOxygenCanItem);
                
                //machines
                modItemDirectory.Add("cargonia_chem_mixer", ChemMixer.CreateChemMixer);
                
                //recipies
                ChemHelper.InitMixerRecipes();
                ReagentHelper.InitReagentData();
            };

            // Add what dr. jackson might have in stock
            ModHook.OnPlaceInventorInventoryItemLate += (List<GameItem> items) =>
            {
                // 50% chance dr. jackson will have the purple blood synthesizer in stock
            };
            
        }
        public void OnEnable()
        {
            log.Log("Learner Mod enabled. Enjoy!");
            log.Log("Loading liquids");
            //log.Log(LiquidDictionary.InitLiquidElement()[0]);
            foreach (Liquid liquid in LiquidDictionary.InitLiquids())
            {
                LiquidDictionary.RegisterLiquid(liquid);
            }
            foreach(KeyValuePair<string, Liquid> liquid in Liquid.LiquidDict)
            {
                log.Log(liquid.Key);
            }

        }
        public void OnDisable()
        {
            log.Log("Learner Mod disabled. Goodbye!");
        }

        private void LoadLiquid(
            String pDisplayName,
            String pIdentifier,
            String pColor,
            int pBaseMaxPurityFromMachine = 12,
            int pBasePurifierRemoveAmount = 4000,
            int pParticleSize = 5,
            int pLethality = 0,
            int pEuphoria = 0,
            int pBoilingPoint = 0,
            bool pEvaporates = false
            )
        {
            Liquid liquid = new()
            {
                displayName = pDisplayName,
                identifier = pIdentifier,
                part = "PART_" + pIdentifier.ToUpperInvariant(),
                currentPart = "CURRENT_PART_" + pIdentifier.ToUpperInvariant(),
                color = pColor,
                baseMaxPurityFromMachine = pBaseMaxPurityFromMachine,
                basePurifierRemoveAmount = pBasePurifierRemoveAmount,
                particleSize = pParticleSize,
                lethality = pLethality,
                euphoria = pEuphoria,
                boilingPoint = pBoilingPoint,
                isEvaporative = pEvaporates,
                
            };
            
            Liquid.Liquids.Add(liquid);
            Liquid.LiquidDict[liquid.identifier] = liquid;
            //return liquid;
        }
    }
}
