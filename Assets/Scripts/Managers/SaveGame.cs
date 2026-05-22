using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    [CreateAssetMenu(fileName = "NewSaveGame", menuName = "Data/SaveGame")]
    public class SaveGame : ScriptableObject
    {
        public int shardsCount = 0;
        public List<int> unlockedSpellsIndex;
        public RunSave run;
        
        public bool UpdateSavedGame()
        {

            if (PlayerMegaSingleton.Instance == null || InventoryController.Instance == null) return false;
            Debug.Log("Updating SaveGame Scriptable Object...");
            shardsCount = GameManager._instance.ShardsCount;
            unlockedSpellsIndex= new List<int>();
            
            foreach (Element_SO element in PlayerMegaSingleton.Instance.playerAttack._unlockedElements)
            {
                int elementIndex = SpellElements.Instance.availableElements.IndexOf(element);
                unlockedSpellsIndex.Add(elementIndex);
            }

            run = new RunSave();
            run.seedSaved = MapController.Instance.seed;
            run.checkpointId = GameManager._instance.LastCheckpointChecked.id;
            
            run.KilledEnemiesIds = new();
            run.DestroyedCratesIds = new();
            run.DestroyedCandleIds = new();
            run.OpenedChestsIds = new();
            run.KilledEnemiesIds.AddRange(EnemyController.killedIds);
            run.DestroyedCratesIds.AddRange(Crate.destroyedIds);
            run.DestroyedCandleIds.AddRange(Candle.destroyedIds);
            run.OpenedChestsIds.AddRange(Chest.openedIds);

            run.inventory = new();
            Debug.Assert(run.inventory != null, "Inventory is null");
            foreach (Slot slot in InventoryController.Instance.slots)
            {
                if (slot.itemData != null)
                {
                    int index = ItemGenerator.Instance._avaiableItems.IndexOf(slot.itemData);
                    int amount = slot.amount;
                    ItemSave itemSave = new ItemSave
                    {
                        index = index,
                        amount = amount
                    };
                    run.inventory.Add(itemSave);
                }
            }

            run.equiped = new();
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotHat.itemData), amount = 1 });
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotChest.itemData), amount = 1 });
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotLegs.itemData), amount = 1 });
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotBoots.itemData), amount = 1 });
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotGloves.itemData), amount = 1 });
            run.equiped.Add(new ItemSave { index = ItemGenerator.Instance._avaiableItems.IndexOf(InventoryController.Instance._slotHotConsumable.itemData), amount = InventoryController.Instance._slotHotConsumable.amount });

            return true;
        }
    }
    [Serializable]
    public struct RunSave
    {
        public int seedSaved;
        public int checkpointId;

        public List<int> KilledEnemiesIds;
        public List<int> DestroyedCratesIds;
        public List<int> DestroyedCandleIds;
        public List<int> OpenedChestsIds;   

        public List<ItemSave> equiped;
        public List<ItemSave> inventory;
    }
    public struct ItemSave
    {
        public int index;
        public int amount;
    }
}

