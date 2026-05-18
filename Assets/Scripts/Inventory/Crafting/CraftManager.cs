using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{

    public class CraftManager : MonoBehaviour
    {
       


        private bool TryCraft(Crafts recipe)
        {
            // check for full inv
            if (InventoryController.Instance.InventoryFull()) return false;

            // check for shards
            if(GameManager._instance.ShardsCount < recipe.RequiredShards) return false;

            // check for items
            foreach (var item in recipe.InputItem)
            {
                if (InventoryController.Instance.GetTotalAmount(item.ItemRequirements) < item.amount)
                {
                    return false;
                }
            }

            return true;
        }

        public void Craft(Crafts recipe)
        {
            
            if (!TryCraft(recipe)) return;

            foreach (var item in recipe.InputItem)
            {
                //quitamos los items del inventario
                InventoryController.Instance.RemoveItem(item.ItemRequirements, false, null, item.amount);
            }
            //gastamos shards
            GameManager._instance.SpendShards(recipe.RequiredShards);
            //añadimos el item crafteado al inventario
            InventoryController.Instance.AddItem(recipe.OutputItem.OutputItem, null, recipe.OutputItem.amount);
        }
    }
}
