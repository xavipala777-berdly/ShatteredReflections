using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class CraftManager : MonoBehaviour
    {
        
        [SerializeField] private List<Crafts> avaiableCrafts = new List<Crafts>();
        private List<ItemData> intemsInventory;


        void Start()
        {

        }


        private bool TryCraft(Crafts recipe)
        {
            foreach (var item in recipe.InputItem)
            {
                if (InventoryController.Instance.GetTotalAmount(item.ItemRequirements) < item.amount)
                {
                    return false;
                }
            }

            if (InventoryController.Instance.InventoryFull()) return false;

            return true;
        }

        public void Craft(Crafts recipe)
        {
            if (!TryCraft(recipe)) return;


            foreach (var item in recipe.InputItem)
            {
                for (int i = 0; i < item.amount; i++)
                {
                    InventoryController.Instance.RemoveItem(item.ItemRequirements, false, null);
                }
                
            }
            for (int i = 0; i < recipe.OutputItem.amount; i++)
            {
                InventoryController.Instance.AddItem(recipe.OutputItem.OutputItem, null);
            }
        }
    }
}
