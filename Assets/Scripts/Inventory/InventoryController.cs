using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class InventoryController : MonoBehaviour
    {

        public static InventoryController Instance;

        public Slot[] slots;
        public GameObject itemUIPrefab; 
        private bool isInstanciated;

        public Dictionary<string, int> invItems = new Dictionary<string, int>();

        [SerializeField] private int slotCount;
        public GameObject[] itemPrefabs;
        public List<ItemData> inventory = new List<ItemData>();

        private ItemData hat;
        private ItemData chest;
        private ItemData legs;
        private ItemData boots;
        private ItemData gloves;
        private ItemData hotConsumable;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void UpdateUI(ItemData data)
        {
            //primer slot que no este usado
            foreach (Slot slot in slots)
            {
                if (!slot.isUsed)
                {
                    
                    GameObject obj = Instantiate(itemUIPrefab, slot.transform);
                    RectTransform rect = obj.GetComponent<RectTransform>();
                    rect.anchoredPosition = Vector2.zero; 
                    rect.localPosition = Vector3.zero;

                    InventoryItem i = obj.GetComponent<InventoryItem>();
                    i.Init(data);
                    slot.currentItem = i;
                    slot.isUsed = true;
                    return;
                }
            }
        }

        public void AddItem(ItemData item)
        {
            if (item.IsStackeable)
            {
                foreach (Slot slot in slots)
                {
                    if (slot.isUsed && slot.currentItem != null && slot.currentItem.itemData == item)
                    {
                        slot.currentItem.AddAmount(1);
                        inventory.Add(item);
                        return; 
                    }
                }
            }
            inventory.Add(item);

            UpdateUI(item);
            
        }

        public void RemoveItem(ItemData item)
        {
            Debug.Log("Manubrio");//Estaria bien hacer esto con el clic derecho.
            if (item.IsStackeable)
            {
                foreach (Slot slot in slots)
                {
                    if (slot.isUsed && slot.currentItem != null && slot.currentItem.itemData == item)
                    {
                        slot.currentItem.RemoveAmount(1);
                        inventory.Remove(item);
                        return;
                    }
                }
            }
            inventory.Remove(item);
            UpdateUI(item);
        }

        public void Equip(ItemData item)
        {
            switch(item.Type)
            {
                case ItemType.Hat:
                    //Equipar en el slot de la cabeza
                    break;
                case ItemType.Chest:
                    //Equipar en el slot de el pecho
                    break;
                case ItemType.Legs:
                    //Slot de las piernas...
                    break;
                case ItemType.Boots:
                    //Slot de las botas..
                    break;
                case ItemType.Gloves:
                    //Guantes
                    break;
                case ItemType.Consumable:
                    //Acceso rapido a algun consumible
                    break;
            }
        }
    }
}