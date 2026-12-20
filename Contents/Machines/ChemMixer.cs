using System.Collections.Generic;
using ProbablyCargonia.Contents.Helpers;
using UnityEngine;

namespace ProbablyCargonia.Contents.Machines;

public class ChemMixer
{
    public static GameItem CreateChemMixer()
    {
        (MachineryPanelRow, PixelWindow, GameGridInventory, GameSlotInventory, MachineryButton)
            tuple = CreateMachineInventoryWindow(8, 8);
        MachineryPanelRow item = tuple.Item1;//horozontal row with name
        PixelWindow itemWindow = tuple.Item2;
        GameGridInventory item2 = tuple.Item3;//where modules live
        GameSlotInventory containerSlot = tuple.Item4;//where water container live
        MachineryButton buttonMix = tuple.Item5;//mixer start button
        
        buttonMix.SetFillWidth(fill: false);
        item.Add(MachineHelper.Panel(
            LocHelper.GetLocalizedMechanic("mech_heating_plate_label_target_temp"), 
            MachineryStack.Horizontal(buttonMix), "target"));
        SetupWaterSlot(containerSlot);
        GameItem machine = ItemDirectory.CreateEmptyItem()
            .SetContentWindow(itemWindow)
            .SetSpriteAndShape("Items/items_tool2", "printer_off");
        
        machine.name = "ChemMaster 3000";
        machine.shortDescription = "A machine that mixes chemicals to synthesize compounds. Is unable to make water.";
        machine.flavorText = "";
        

        machine.unitValue = 500;
        AudioHelper.InitMetalMachine(machine);
        machine.SetGameItemType(TypeHelper.MACHINE);
        machine.EnableTag(ContainerHelper.CONTAINER_TAG);
        machine.EnableTag("CONTAINER_TAG");
        machine.EnableTag(MachineHelper.STANDARD_MACHINE_TAG);
        //machine.EnableTag(PURPLE_BLOOD_SYNTHESIZER_TAG);//Machine name tag
        
        //jar in jar out sprite change
        containerSlot.onSlotAddItemEndFunc = (GameItem gameItem, GameInventory parentInventory, SlotMarker slot) =>
        {
            machine.SetSpriteAndShape("Items/items_tool2", "heating_plate_b");
        };
        containerSlot.onSlotRemoveItemEndFunc = (GameItem gameItem, GameInventory parentInventory, SlotMarker slot) =>
        {
            machine.SetSpriteAndShape("Items/items_tool2", "heating_plate");
        };
        
        buttonMix.SetCallback(() =>
        {
            GameItem liquidContainer = containerSlot.childItem;
            Debug.Log(containerSlot.childItem.name);
            foreach (var liquid in WaterHelper.GetLiquidParts(liquidContainer))
            {
                Debug.Log(liquid);
            }
            if (liquidContainer is null)
                return;
            
            Dictionary<string, int> output = 
                ChemHelper.MixReaction(ChemHelper.GetLiquids(liquidContainer));
            ChemHelper.SetLiquids(liquidContainer, output);
        });
        return machine;
    }
    
    public static (MachineryPanelRow, PixelWindow, GameGridInventory, GameSlotInventory, MachineryButton) CreateMachineInventoryWindow(
        int width, 
        int height, 
        bool isDraggable = true, 
        bool isCentered = true, 
        int minWidth = 150)
    {
        GameGridInventory gameGridInventory = new GameGridInventory(4, 4);//modules
        GameSlotInventory gameSlotInventory = new GameSlotInventory();
        MachineryButton machineryButton = new MachineryButton("Mix");
        gameSlotInventory.slotPriorityFunc = (GameItem _, GameInventory _, SlotMarker _) => 3;//water
        PixelWindow pixelWindow = MachineHelper.CreateMachineryWindow(
            isDraggable, 
            MachineHelper.Panel(
                LocHelper.GetLocalizedMechanic("mech_heating_plate_label_module"), 
                gameGridInventory, "module"), 
            MachineHelper.Panel(
                LocHelper.GetLocalizedMechanic("mech_heating_plate_label_container"),
                gameSlotInventory, "container"));
        return ((MachineryPanelRow)pixelWindow.childElement, pixelWindow, gameGridInventory, gameSlotInventory, machineryButton);
    }

    private static void SetupWaterSlot(GameSlotInventory waterSlot)
    {
        waterSlot.mayInventoryAddItemFunc = (GameItem item, GameInventory _) => GeneralHelper.IsItemOwned(item) && item.IsTag("LIQUID_CONTAINER_TAG");
        waterSlot.SetBackgroundFadeSprite("Items/water_container4", "xl");
    }
}