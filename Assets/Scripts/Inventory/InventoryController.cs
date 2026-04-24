using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SR_MXM
{
    public class InventoryController : MonoBehaviour
    {

        public static InventoryController Instance;

        public Slot[] slots;
        public GameObject itemUIPrefab;

        public Dictionary<string, int> invItems = new Dictionary<string, int>();

        public List<ItemData> inventory = new List<ItemData>();

        private ItemData hat;//Estaria bien asignar estos a los items que les toca a la hora de aplicar las modificaciones de stats.
        private ItemData chest;
        private ItemData legs;
        private ItemData boots;
        private ItemData gloves;
        private ItemData hotConsumable;
        [SerializeField] private Slot _slotHat;
        [SerializeField] private Slot _slotChest;
        [SerializeField] private Slot _slotLegs;
        [SerializeField] private Slot _slotBoots;
        [SerializeField] private Slot _slotGloves;
        [SerializeField] private Slot _slotHotConsumable;

        [SerializeField] private GameObject pj;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);//Aun que no haria falta al 100% ya que a penas hay cambios de escena
            Instance = this;
        }

        private void UpdateUI(ItemData data)
        {
            //primer slot que no este usado
            foreach (Slot slot in slots)
            {
                if (!slot.isUsed)
                {
                    
                    slot.itemData = data;
                    slot.icon.sprite = data.Icon;
                    slot.isUsed = true;
                    return;
                }
            }
        }

        public bool InventoryFull()
        {
            foreach (Slot sloti in slots)
            {
                if (!sloti.isUsed)
                {
                    return false;
                }
            }
            return true;
        }

        public void AddItem(ItemData item, Slot slot)
        {
            if (InventoryFull())
            {
                Debug.Log("inventari full");
                return;
            }

            if (slot == null)
            {
                if (item.IsStackeable)
                {
                    foreach (Slot sloti in slots)
                    {
                        if (sloti.isUsed && sloti.itemData == item)
                        {
                            sloti.AddAmount(1);
                            Debug.Log("Stacked: " + sloti.amount);
                            inventory.Add(item);
                            return;
                        }
                    }
                }

            }
            else {
                foreach (Slot sloti in slots)
                {
                    if (!sloti.isUsed)
                    {
                        sloti.itemData = item;
                        sloti.icon.sprite = item.Icon;
                        sloti.isUsed = true;
                        sloti.SetAmount(slot.amount);
                        inventory.Add(item);
                        return;
                    }
                }
            }

            inventory.Add(item);

            UpdateUI(item);

        }

        public void RemoveItem(ItemData item, bool drop, Slot slot)
        {
            if(drop)
            {
                DropItem(item);
            }
            if (slot.isUsed && slot.itemData != null && slot.itemData == item)
            {
                bool deleted = slot.RemoveAmount(1);
                Debug.Log("Amount al quitar: " + slot.amount);
                Debug.Log("Drop " + drop);
                
                if (deleted)
                {
                    inventory.Remove(item);
                    
                    slot.SetAmount(1);//le pongo 1 para que cuando entre un item siempre tenga minimo 1
                    slot.itemData = null;
                    slot.isUsed = false;
                    slot.icon.sprite = null;
                }
                else if (slot == null)
                {
                    inventory.Remove(item);
                }
            }



        }
        public void DropItem(ItemData item)
        {
            if (item.Prefab != null)
            {

                Vector3 spawnPos = pj.transform.position;

                GameObject i = Instantiate(item.Prefab, spawnPos, Quaternion.identity);//Pool porfavor
                i.GetComponentInChildren<Item>().Init(item);
            }
        }

        public void Equip(ItemData item, Slot slot)
        {
            Slot targ = null;
            if (item == null) return;
            switch (item.Type)
            {
                case ItemType.Hat:
                    hat = item;
                    targ = _slotHat;
                    //Equipar en el slot de la cabeza
                    break;
                case ItemType.Chest:
                    chest = item;
                    targ = _slotChest;
                    //Equipar en el slot de el pecho
                    break;
                case ItemType.Legs:
                    legs = item;
                    targ = _slotLegs;
                    //Slot de las piernas...
                    break;
                case ItemType.Boots:
                    boots = item;
                    targ = _slotBoots;
                    //Slot de las botas..
                    break;
                case ItemType.Gloves:
                    gloves = item;
                    targ = _slotGloves;
                    //Guantes
                    break;
                case ItemType.Consumable:
                    hotConsumable = item;
                    targ = _slotHotConsumable;
                    //Acceso rapido a algun consumible
                    break;
            }

            if (targ != null)
            {
                //si ya había algo equipado, lo devolvemos
                if (targ.isUsed)
                {
                    AddItem(targ.itemData, targ);
                    //destruimos el objeto visual anterior (de la armor(
                    targ.icon.sprite = null;
                    targ.isUsed = false;
                    targ.itemData = null;
                }

                //quitamos el ítem del inventario
                RemoveItem(item, false, targ);

                slot.itemData = null;
                slot.icon.sprite = null;
                slot.isUsed = false;
                targ.SetAmount(slot.amount);
                slot.SetAmount(0);
                targ.icon.sprite = item.Icon;
                targ.itemData = item;
                targ.isUsed = true;
                
            }
        }
        public void UnEquip(ItemData item, Slot slot)
        {
            Debug.Log("QUITA");
            Slot targ = null;
            if (item == null) return;
            switch (item.Type)
            {
                case ItemType.Hat:
                    hat = item;
                    targ = _slotHat;
                    break;
                case ItemType.Chest:
                    chest = item;
                    targ = _slotChest;
                    break;
                case ItemType.Legs:
                    legs = item;
                    targ = _slotLegs;
                    break;
                case ItemType.Boots:
                    boots = item;
                    targ = _slotBoots;
                    break;
                case ItemType.Gloves:
                    gloves = item;
                    targ = _slotGloves;
                    break;
                case ItemType.Consumable:
                    hotConsumable = item;
                    targ = _slotHotConsumable;
                    break;
            }

            if (targ != null)
            {
                //si ya había algo equipado, lo devolvemos
                if (targ.isUsed)
                {
                    AddItem(targ.itemData, targ);
                    Debug.Log("Desnudarsus");
                    //cambiamos el objeto visual anterior (de la armor(
                    targ.SetAmount(0);
                    targ.icon.sprite = null;
                    targ.isUsed = false;
                    targ.itemData = null;
                }

            }
        }
    }
}