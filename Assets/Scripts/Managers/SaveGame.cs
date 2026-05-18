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
            if (PlayerMegaSingleton.Instance == null) return false;


            shardsCount = GameManager._instance.ShardsCount;
            unlockedSpellsIndex= new List<int>();
            
            foreach (Element_SO element in PlayerMegaSingleton.Instance.PlayerAttack._unlockedElements)
            {
                int elementIndex = SpellElements.Instance.availableElements.IndexOf(element);
                unlockedSpellsIndex.Add(elementIndex);
            }

            run = new RunSave();
            run.KilledEnemiesIds.AddRange(EnemyController.killedIds);
            run.DestroyedCratesIds.AddRange(Crate.destroyedIds);
            run.DestroyedCandleIds.AddRange(Candle.destroyedIds);
            run.OpenedChestsIds.AddRange(Chest.openedIds);


            return true;
        }
    }
    [Serializable]
    public struct RunSave
    {
        public int seedSaved;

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

