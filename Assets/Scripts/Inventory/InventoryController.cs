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
                    break;
                }
            }
        }
        public void RefreshUI()
        {
            foreach (Slot slot in slots)
            {
                foreach (Transform child in slot.transform)
                {
                    Destroy(child.gameObject);
                }
                slot.isUsed = false;
            }

            foreach (ItemData data in inventory)
            {
                UpdateUI(data);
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
            inventory.Remove(item);
            //Faltan cosetes
        }
    }
}