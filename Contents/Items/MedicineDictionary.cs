namespace ProbablyCargonia.Contents.Items;

public class MedicineDictionary
{
    public static GameItem CreateAloxadoneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Aloxadone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_aloxadone");;
        item.name = "Aloxadone Ointment";
        item.shortDescription = "A cryogenics chemical. Used to treat severe burns and frostbite.";
        item.flavorText = "A cryogenics chemical. Used to treat severe burns and frostbite via regeneration of the affected tissue. Works regardless of the patient being alive or dead.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreateAloxadoneSmallItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Aloxadone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_aloxadone_small");
        item.name = "Aloxadone Ointment";
        item.shortDescription = "A cryogenics chemical. Used to treat severe burns and frostbite.";
        item.flavorText = "A cryogenics chemical. Used to treat severe burns and frostbite via regeneration of the affected tissue. Works regardless of the patient being alive or dead.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateArithrazineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Arithrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_arithrazine");;
        item.name = "Arithrazne Pill";
        item.shortDescription = "A mildly unstable medication used for the most extreme case of radiation poisoning. Exerts minor stress on the body..";
        item.flavorText = "A mildly unstable medication used for the most extreme case of radiation poisoning. Exerts minor stress on the body.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreateArithrazineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Arithrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_arithrazine_box");
        item.name = "Box of Arithrazne";
        item.shortDescription = "A mildly unstable medication used for the most extreme case of radiation poisoning. Exerts minor stress on the body..";
        item.flavorText = "A mildly unstable medication used for the most extreme case of radiation poisoning. Exerts minor stress on the body.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateBicaridineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Bicardine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_bicardine");;
        item.name = "Bicardine Injector";
        item.shortDescription = "Standard Prescription for general wounds.";
        item.flavorText = "An analgesic which is highly effective at treating brute damage. It's useful for stabilizing people who have been severely beaten, as well as treating less life-threatening injuries.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateBruizineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Bruizine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_bruzine_small");;
        item.name = "Bruzine Syrup Packet";
        item.shortDescription = "It taste like candy.";
        item.flavorText = "Originally developed as a cough medicine, it turns out this chemical is wildly effective at treating blunt force trauma.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateBruizineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Bruizine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_bruzine_box");;
        item.name = "Box of Bruzine Syrup";
        item.shortDescription = "It taste like candy.";
        item.flavorText = "Originally developed as a cough medicine, it turns out this chemical is wildly effective at treating blunt force trauma.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateCryoxadoneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Cryoxadone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_cryoxadone");;
        item.name = "Cryoxadone Pill";
        item.shortDescription = "Required for cryogenic sleep.";
        item.flavorText = "Required for the proper function of cryogenics. Heals all standard types of damage, but only works in temperatures under 213K. It can treat and rejuvenate plants when applied in small doses.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateCryoxadoneBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Cryoxadone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_cryoxadone_box");
        item.name = "Box of Cryoxadone";
        item.shortDescription = "Required for cryogenic sleep.";
        item.flavorText = "Required for the proper function of cryogenics. Heals all standard types of damage, but only works in temperatures under 213K. It can treat and rejuvenate plants when applied in small doses.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateCryptobiolinItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Cryptobiolin")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_cryptobiolin");
        item.name = "Cryptobiolin Pill";
        item.shortDescription = "Tastes sweet and slurrs your speech.";
        item.flavorText = "Causes confusion and dizziness. Tastes sweet.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        item.ApplyContrabandFeatureToChildren();
        return item;
    }
    public static GameItem CreateCryptobiolinBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Cryptobiolin")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_cryptobiolin_box");
        item.name = "Box of Cryptobiolin";
        item.shortDescription = "Tastes sweet and slurrs your speech.";
        item.flavorText = "Causes confusion and dizziness. Tastes sweet.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        item.ApplyContrabandFeatureToChildren();
        return item;
    }
    public static GameItem CreateDermalineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dermaline")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dermaline");;
        item.name = "Dermaline Ointment";
        item.shortDescription = "An advanced chemical that is more effective at treating burn damage than kelotane.";
        item.flavorText = "An advanced chemical that is more effective at treating burn damage than kelotane..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreateDermalineSmallItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dermaline")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dermaline_small");
        item.name = "Dermaline Ointment";
        item.shortDescription = "An advanced chemical that is more effective at treating burn damage than kelotane.";
        item.flavorText = "An advanced chemical that is more effective at treating burn damage than kelotane..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDexalinItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dexaline")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dexaline");
        item.name = "Dexaline Pill";
        item.shortDescription = "Used for treating minor oxygen deprivation and bloodloss. A required reagent for dexalin plus.";
        item.flavorText = "Used for treating minor oxygen deprivation and bloodloss. A required reagent for dexalin plus.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDexalinBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dexaline")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dexaline_box");
        item.name = "Box of Dexaline";
        item.shortDescription = "Used for treating minor oxygen deprivation and bloodloss. A required reagent for dexalin plus.";
        item.flavorText = "Used for treating minor oxygen deprivation and bloodloss. A required reagent for dexalin plus.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDexalinPlusItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dexaline Plus")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dexaline_plus");
        item.name = "Dexaline Plus Pill";
        item.shortDescription = "Used in treatment of extreme cases of oxygen deprivation and bloodloss. Flushes heartbreaker toxin out of the blood stream.";
        item.flavorText = "Used in treatment of extreme cases of oxygen deprivation and bloodloss. Flushes heartbreaker toxin out of the blood stream.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDexalinPlusBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dexaline Plus")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dexaline_plus_box");
        item.name = "Box of Dexaline Plus";
        item.shortDescription = "Used in treatment of extreme cases of oxygen deprivation and bloodloss. Flushes heartbreaker toxin out of the blood stream.";
        item.flavorText = "Used in treatment of extreme cases of oxygen deprivation and bloodloss. Flushes heartbreaker toxin out of the blood stream.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDiphenhydramineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("DiphenhydramineItem")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_diphenhydramine");;
        item.name = "DiphenhydramineItem Pill";
        item.shortDescription = "Feels chalky.";
        item.flavorText = "Rapidly purges the body of histamine, reduces jitteriness, causes drowsiness, and treats poison damage. Often included in sleep medication.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDiphenhydramineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("DiphenhydramineItem")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_diphenhydramine_box");
        item.name = "Box of Diphenhydramine";
        item.shortDescription = "Feels chalky.";
        item.flavorText = "Rapidly purges the body of histamine, reduces jitteriness, causes drowsiness, and treats poison damage. Often included in sleep medication.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDiphenylmethylamineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Diphenylmethylamine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_diphenylmethylamine");
        item.name = "Diphenylmethylamine Pill";
        item.shortDescription = "Keeps you awake.";
        item.flavorText = "A more stable medicine than ethyloxyephedrine. Useful for keeping someone awake.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDiphenylmethylamineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Diphenylmethylamine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_diphenylmethylamine_box");
        item.name = "Box of Diphenylmethylamine";
        item.shortDescription = "Keeps you awake.";
        item.flavorText = "A more stable medicine than ethyloxyephedrine. Useful for keeping someone awake.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDoxarubixadoneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Doxarubixadone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_doxarubixadone");
        item.name = "Doxarubixadone Injector";
        item.shortDescription = "Only works during cryogenic sleep.";
        item.flavorText = "A cryogenics chemical. Heals cellular damage caused by dangerous gasses and chemicals. Seems to be bubbling";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDyloveneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dylovene")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dylovine");
        item.name = "Dylovene Capsule";
        item.shortDescription = "Standard anti-toxin.";
        item.flavorText = "A broad-spectrum anti-toxin, which treats toxin damage in organisms. Overdosing will cause vomiting, dizzyness and pain..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateDyloveneBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Dylovene")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_dylovine_box");
        item.name = "Box of Dylovene";
        item.shortDescription = "Standard anti-toxin.";
        item.flavorText = "A broad-spectrum anti-toxin, which treats toxin damage in organisms. Overdosing will cause vomiting, dizzyness and pain..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateEpinephrineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Epinephrine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_epinephrine");
        item.name = "Epinephrine Injector";
        item.shortDescription = "Commonly found in the form of emergency medipens.";
        item.flavorText = "An effective stabilizing chemical used to keep a critical person from dying to asphyxiation while patching up minor damage during crit. Flushes heartbreaker toxin out the blood stream at the cost of more epinephrine.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateEthyloxyephedrineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ethyloxyephedrine");
        item.name = "Ethyloxyephedrine Vial";
        item.shortDescription = "A mildly unstable medicine derived from desoxyephedrine, primarily used to combat narcolepsy.";
        item.flavorText = "A mildly unstable medicine derived from desoxyephedrine, primarily used to combat narcolepsy.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateEthyloxyephedrineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ethyloxyephedrine_box");
        item.name = "Box of Ethyloxyephedrine";
        item.shortDescription = "A mildly unstable medicine derived from desoxyephedrine, primarily used to combat narcolepsy.";
        item.flavorText = "A mildly unstable medicine derived from desoxyephedrine, primarily used to combat narcolepsy.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateEthylredoxrazineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ethylredoxrazine");
        item.name = "Ethylredoxrazine Syrup Packet";
        item.shortDescription = "Takes the fun out of drinking.";
        item.flavorText = "Neutralises the effects of alcohol in the blood stream. Though it is commonly needed, it is rarely requested.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateEthylredoxrazineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ethylredoxrazine_box");
        item.name = "Box of Ethylredoxrazine";
        item.shortDescription = "Takes the fun out of drinking.";
        item.flavorText = "Neutralises the effects of alcohol in the blood stream. Though it is commonly needed, it is rarely requested.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateHaloperidolItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Haloperidol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_haloperidol");
        item.name = "Haloperidol Pill";
        item.shortDescription = "Does not cure overdoses.";
        item.flavorText = "Removes most stimulating and hallucinogenic drugs. Reduces druggy effects and jitteriness. Causes drowsiness.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateHaloperidolBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_haloperidol_box");
        item.name = "Box of Haloperidol";
        item.shortDescription = "Does not cure overdoses.";
        item.flavorText = "Removes most stimulating and hallucinogenic drugs. Reduces druggy effects and jitteriness. Causes drowsiness.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateHyronalinItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Hyronalin")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_hyronalin");
        item.name = "Hyronalin Vial";
        item.shortDescription = "Made with radium to cure radiation.";
        item.flavorText = "A weak treatment for radiation damage. A precursor to arithrazine and phalanximine. Can cause vomiting.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateHyronalinBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Hyronalin")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_hyronalin_box");
        item.name = "Box of Hyronalin";
        item.shortDescription = "Made with radium to cure radiation.";
        item.flavorText = "A weak treatment for radiation damage. A precursor to arithrazine and phalanximine. Can cause vomiting.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateInaprovalineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_inaprovaline");
        item.name = "Inaprovaline";
        item.shortDescription = "Often kept in medkits.";
        item.flavorText = "Inaprovaline is a synaptic stimulant and cardiostimulant, commonly used to treat asphyxiation damage caused during critical states and reduce bleeding. Used in many advanced medicines..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateInaprovalineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_inaprovaline_box");
        item.name = "Box of Inaprovaline";
        item.shortDescription = "Often kept in medkits.";
        item.flavorText = "Inaprovaline is a synaptic stimulant and cardiostimulant, commonly used to treat asphyxiation damage caused during critical states and reduce bleeding. Used in many advanced medicines..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateInsuzineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_insuzine");
        item.name = "Insuzine Spray";
        item.shortDescription = "Seems to be frosty";
        item.flavorText = "Rapidly repairs dead tissue caused by electrocution, but cools you slightly. Completely freezes the patient when overdosed.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateInsuzineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_insuzine_box");
        item.name = "Box of Insuzine";
        item.shortDescription = "Seems to be frosty";
        item.flavorText = "Rapidly repairs dead tissue caused by electrocution, but cools you slightly. Completely freezes the patient when overdosed.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateIpecacItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Inpecac")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_inpecac");
        item.name = "Inpecac Vial";
        item.shortDescription = "Drink next to a sink.";
        item.flavorText = "A rapid-acting emetic. Useful for stopping unmetabolized poisons, or mass-vomiting sessions.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreateIpecacBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Inpecac")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_inpecac_box");
        item.name = "Box of Inpecac";
        item.shortDescription = "Looks like ink.";
        item.flavorText = "A rapid-acting emetic. Useful for stopping unmetabolized poisons, or mass-vomiting sessions.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateKelotaneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Kelotane")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_kelotane");
        item.name = "Kelotane Ointment";
        item.shortDescription = "Makes your skin dry.";
        item.flavorText = "Treats burn damage. Overdosing greatly reduces the body's ability to retain water..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateKelotaneSmallItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Kelotane")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_kelotane_small");
        item.name = "Kelotane Ointment";
        item.shortDescription = "Makes your skin dry.";
        item.flavorText = "Treats burn damage. Overdosing greatly reduces the body's ability to retain water..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateLacerinolItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Lacerinol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_lacerinol");
        item.name = "Lacerinol Ointment";
        item.shortDescription = "Feels hot and cold to the touch.";
        item.flavorText = "A fairly unreactive chemical that boosts collagen sythesis to incredible levels, healing slash trauma..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateLacerinolSmallItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Lacerinol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_lacerinol_small");
        item.name = "Lacerinol Ointment";
        item.shortDescription = "Feels hot and cold to the touch.";
        item.flavorText = "A fairly unreactive chemical that boosts collagen sythesis to incredible levels, healing slash trauma..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateLeporazineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_leporazine");
        item.name = "Leporazine Injector";
        item.shortDescription = "Warms you right up.";
        item.flavorText = "A chemical used to stabilize body temperature and rapidly cure cold damage. Great for unprotected EVA travel, but prevents the use of cryogenic tubes.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateLipozineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Lipozine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_lipozine");
        item.name = "Lipozine Syrup";
        item.shortDescription = "Makes you hungry.";
        item.flavorText = "A chemical that accelerates metabolism, causing the user to hunger faster.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateLipozineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_lipozine_box");
        item.name = "Box of Lipozine";
        item.shortDescription = "Makes you hungry.";
        item.flavorText = "A chemical that accelerates metabolism, causing the user to hunger faster.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateMannitolItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Mannitol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_mannitol");
        item.name = "Mannitol Pill";
        item.shortDescription = "Cures headaches.";
        item.flavorText = "Cures headaches and tastes sweet.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateMannitolBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Mannitol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_mannitol_box");
        item.name = "Box of Mannitol";
        item.shortDescription = "Cures headaches.";
        item.flavorText = "Cures headaches and tastes sweet.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateNecrosolItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Necrosol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_necrosol");
        item.name = "Necrosol Spray";
        item.shortDescription = "occasionally carried by hydroplant suppliers.";
        item.flavorText = "A necrotic substance that seems to be able to heal frozen corpses. It can treat and rejuvenate plants when applied in small doses.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateNecrosolBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Necrosol")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_necrosol_box");
        item.name = "Box of Necrosol";
        item.shortDescription = "Found only in Higher Level Labs.";
        item.flavorText = "A necrotic substance that seems to be able to heal frozen corpses. It can treat and rejuvenate any plant in any condition.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateOculineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Oculine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_oculine");
        item.name = "Oculine Spray";
        item.shortDescription = "Spray directly into the eye.";
        item.flavorText = "A simple saline compound used to treat the eyes via ingestion.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateOculineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Oculine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_oculine_box");
        item.name = "Box of Oculine";
        item.shortDescription = "Spray directly into the eye.";
        item.flavorText = "A simple saline compound used to treat the eyes via ingestion.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateOmnizineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Omnizine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_omnizine");
        item.name = "Omnizine Injector";
        item.shortDescription = "The miracle drug.";
        item.flavorText = "A soothing milky liquid with an iridescent gleam. A well known conspiracy theory says that its origins remain a mystery because revealing the secrets of its production would render most commercial pharmaceuticals obsolete.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateOpporozidoneItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Opporozidone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_opporozidone");
        item.name = "Opporozidone Spray";
        item.shortDescription = "Some believe this can resurrect the dead.";
        item.flavorText = "A difficult to synthesize cryogenic drug used to regenerate rotting tissue and brain matter..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateOpporozidoneBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Opporozidone")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_opporozidone_box");
        item.name = "Box of Opporozidone";
        item.shortDescription = "Some believe this can resurrect the dead.";
        item.flavorText = "A difficult to synthesize cryogenic drug used to regenerate rotting tissue and brain matter..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePhalanximineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_phalanximine");
        item.name = "Phalanximine Spray";
        item.shortDescription = "Smells horrible.";
        item.flavorText = "An advanced chemical used in the treatment of cancer. Causes moderate radiation poisoning, acid burns, and vomiting on organics. Can potentially remove the death gene on plants.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePhalanximineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_phalanximine_box");
        item.name = "Phalanximine Vial";
        item.shortDescription = "Smells horrible.";
        item.flavorText = "An advanced chemical used in the treatment of cancer. Causes moderate radiation poisoning, acid burns, and vomiting on organics. Can potentially remove the death gene on plants.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePotassiumIodideItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_potassium_iodide");
        item.name = "Potassium Iodide Pill";
        item.shortDescription = "Protects against radiation.";
        item.flavorText = "Will reduce the damaging effects of radiation by 90%. Prophylactic use only.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreatePotassiumIodideBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_potassium_iodide_box");
        item.name = "Box of Potassium Iodide";
        item.shortDescription = "Protects against radiation.";
        item.flavorText = "Will reduce the damaging effects of radiation by 90%. Prophylactic use only.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePsicodineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_psicodine");
        item.name = "Psicodine Pill";
        item.shortDescription = "Happy pills.";
        item.flavorText = "Suppresses anxiety and other various forms of mental distress. Overdose causes hallucinations and minor toxin damage.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePsicodineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_psicodine_box");
        item.name = "Box of Psicodine";
        item.shortDescription = "Happy pills.";
        item.flavorText = "Suppresses anxiety and other various forms of mental distress. Overdose causes hallucinations and minor toxin damage.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePuncturaseItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_puncturase");
        item.name = "Puncturase Ointment";
        item.shortDescription = "Makes your wound bubbles.";
        item.flavorText = "A fizzy chemical that helps rebuild trauma caused by stab wounds, leaving a slight amount of tissue damage behind.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreatePuncturaseSmallItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_puncturase_small");
        item.name = "Puncturase Ointment";
        item.shortDescription = "Makes your wound bubbles.";
        item.flavorText = "A fizzy chemical that helps rebuild trauma caused by stab wounds, leaving a slight amount of tissue damage behind.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePyrazineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_pyrazine");
        item.name = "Pyrazine";
        item.shortDescription = "Heals burns and leave no scars.";
        item.flavorText = "Efficiently heals burns from the hottest of fires. Causes massive internal bleeding when overdosed..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreatePyrazineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Pyrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_pyrazine_box");
        item.name = "Box of Pyrazine";
        item.shortDescription = "Heals burns and leave no scars.";
        item.flavorText = "Efficiently heals burns from the hottest of fires. Causes massive internal bleeding when overdosed..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSiderlacItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Siderlac Syrup Packet")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_siderlac_small");
        item.name = "Siderlac Syrup Packet";
        item.shortDescription = "Cures heartburn.";
        item.flavorText = "A milky, powerful anti-caustic medicine derived from plants..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSiderlacBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Box of Siderlac Syrup")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_siderlac_box");
        item.name = "Box of Siderlac Syrup";
        item.shortDescription = "Cures heartburn.";
        item.flavorText = "A milky, powerful anti-caustic medicine derived from plants..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSigynateItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Sigynate")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_sigynate_small");
        item.name = "Sigynate Syrup";
        item.shortDescription = "Do not take with arithrazine.";
        item.flavorText = "A thick pink syrup useful for neutralizing acids and soothing trauma caused by acids. Tastes sweet!";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSigynateBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Sigynate")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_sigynate_box");
        item.name = "Box of Sigynate Syrup";
        item.shortDescription = "Do not take with arithrazine.";
        item.flavorText = "A thick pink syrup useful for neutralizing acids and soothing trauma caused by acids. Tastes sweet!";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSynaptizineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_synaptizine");
        item.name = "Synaptizine";
        item.shortDescription = "Jolts your brain.";
        item.flavorText = "A toxic chemical that makes user resistant to stuns and head truama.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateSynaptizineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_synaptizine_box");
        item.name = "Box of Synaptizine";
        item.shortDescription = "Jolts your brain.";
        item.flavorText = "A toxic chemical that makes user resistant to stuns and head truama.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateTranexamicAcidItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Tranexamic Acid")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_tranexamic_acid");
        item.name = "Tranexamic Acid Vial";
        item.shortDescription = "Usually processed instead of direct use.";
        item.flavorText = "A blood-clotting medicine used to prevent profuse bleeding. Causes heavier bleeding on overdose. Commonly found in small doses within emergency medipens.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateTranexamicAcidBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Tranexamic Acid")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_tranexamic_acid_box");
        item.name = "Box of Tranexamic Acid";
        item.shortDescription = "Usually processed instead of direct use.";
        item.flavorText = "A blood-clotting medicine used to prevent profuse bleeding. Causes heavier bleeding on overdose. Commonly found in small doses within emergency medipens.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    
    public static GameItem CreateTricordrazineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Tricordrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_tricordrazine");
        item.name = "Tricordrazine Vial";
        item.shortDescription = "A Well rounded solution for an emergency.";
        item.flavorText = "A wide-spectrum stimulant, originally derived from cordrazine. Treats minor damage of all basic health types as long as the user is not heavily wounded. Best used as an additive to other chemicals..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateTricordrazineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetName("Tricordrazine")
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_tricordrazine_box");
        item.name = "Box of Tricordrazine";
        item.shortDescription = "A Well rounded solution for an emergency.";
        item.flavorText = "A wide-spectrum stimulant, originally derived from cordrazine. Treats minor damage of all basic health types as long as the user is not heavily wounded. Best used as an additive to other chemicals..";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateUltravasculineItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ultravasculine");
        item.name = "Ultravasculine Injector";
        item.shortDescription = "A reactive anti-toxin.";
        item.flavorText = "A complicated anti-toxin solution that quickly flushes out toxin while causing minor stress on the body. Reacts with histamine, duplicating itself while flushing it out. Overdose causes extreme pain.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateUltravasculineBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_ultravasculine_box");
        item.name = "Box of Ultravasculine";
        item.shortDescription = "A reactive anti-toxin.";
        item.flavorText = "A complicated anti-toxin solution that quickly flushes out toxin while causing minor stress on the body. Reacts with histamine, duplicating itself while flushing it out. Overdose causes extreme pain.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateStellibininItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_stellibinin");
        item.name = "Stellibinin Syrup Packet";
        item.shortDescription = "A natural anti-toxin.";
        item.flavorText = "A natual anti-toxin with particular effectiveness against amatoxin.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
    public static GameItem CreateStellibininBoxItem()
    {
        GameItem item = ItemDirectory.CreateEmptyItem()
            .SetSpriteAndShapeFromMod("probably_cargonia", "medicine_stellibinin_box");
        item.name = "Box of Stellibinin";
        item.shortDescription = "A natural anti-toxin.";
        item.flavorText = "A natual anti-toxin with particular effectiveness against amatoxin.";
        item.SetGameItemType(TypeHelper.MEDICAL);
        item.SetValue(50L);
        return item;
    }
}