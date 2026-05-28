using System;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class InventoryController : MonoBehaviour
    {

        public static event Action<int> OnMaxHpChanged;
        public static event Action<int> OnATKChanged;
        public static event Action<int> OnDEFChanged;
        public static event Action<float> OnMaxMpChanged;


        public static InventoryController Instance;

        //public Dictionary<string, int> invItems = new Dictionary<string, int>();

        public List<ItemData> inventory = new List<ItemData>();

        /*        private ItemData hat;//Estaria bien asignar estos a los items que les toca a la hora de aplicar las modificaciones de stats.
                private ItemData chest;
                private ItemData legs;
                private ItemData boots;
                private ItemData gloves;
                private ItemData hotConsumable;*/

        public GameObject panelInventory;
        public GameObject panelCraft;


        private Dictionary<ItemType, List<StatModifier>> modsList = new Dictionary<ItemType, List<StatModifier>>();

        [Header("Slots")]
        public Slot[] slots;


        [SerializeField] public Slot _slotHat;
        [SerializeField] public Slot _slotChest;
        [SerializeField] public Slot _slotLegs;
        [SerializeField] public Slot _slotBoots;
        [SerializeField] public Slot _slotGloves;
        [SerializeField] public Slot _slotHotConsumable;

        [SerializeField] private GameObject pj;



        /////////CHEATS

        [SerializeField] private ItemData op;
        [SerializeField] private ItemData minihealthPotis;
        [SerializeField] private ItemData minimanaPotis;
        [SerializeField] private ItemData bananas;
        public void CheatOP()
        {
            Debug.Log("CHEAAAT");
            AddItem(op, null);
            AddItem(minimanaPotis, null, 10);
            AddItem(minihealthPotis, null, 10);
            AddItem(bananas, null, 10);
        }
        /////////CHEATS
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            //DontDestroyOnLoad(gameObject);//Aun que no haria falta al 100% ya que a penas hay cambios de escena
            Instance = this;
        }


        private void Start()
        {
            Debug.Log(PlayerMegaSingleton.Instance);
            Debug.Log(PlayerMegaSingleton.Instance.playerStats.stats); 
            Debug.Log(PlayerMegaSingleton.Instance.playerStats.stats.Attack);
            Debug.Log(PlayerMegaSingleton.Instance.playerStats.stats.Defense);
            Debug.Log(PlayerMegaSingleton.Instance.playerStats.stats.MaxHP);
            Debug.Log(PlayerMegaSingleton.Instance.playerStats.stats.MaxMp);
            //OnATKChanged?.Invoke(PlayerMegaSingleton.Instance.playerStats.stats.Attack);
            //OnDEFChanged?.Invoke(PlayerMegaSingleton.Instance.playerStats.stats.Defense);
            OnMaxHpChanged?.Invoke(PlayerMegaSingleton.Instance.playerStats.stats.MaxHP);
            OnMaxMpChanged?.Invoke(PlayerMegaSingleton.Instance.playerStats.stats.MaxMp);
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

        public int GetTotalAmount(ItemData item)
        {
            int total = 0;
            foreach (Slot slot in slots)
            {
                if (slot.isUsed && slot.itemData == item)
                {
                    total += slot.amount;
                }
            }
            return total;
        }

        /*public void UseForCrafting(ItemData itemData, int amount)
        {

        }*/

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



        public void AddItem(ItemData item, Slot slot, int amount = 1)
        {


            if (slot == null)
            {
                if (item.IsStackeable)
                {
                    if(_slotHotConsumable.itemData == item)
                    {
                        _slotHotConsumable.AddAmount(amount);
                        return;
                    }
                    foreach (Slot sloti in slots)
                    {
                        if (sloti.isUsed && sloti.itemData == item)
                        {
                            sloti.AddAmount(amount);
                            Debug.Log("Stacked: " + sloti.amount);
                            return;
                        }
                    }
                }

            }
            else
            {
                if (InventoryFull())
                {
                    Debug.Log("inventari full");
                    return;
                }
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

        public void RemoveItem(ItemData item, bool drop, Slot slot, int amount = 1)
        {

            if (slot == null)
            {
                int remainingAmount = amount;
                foreach (Slot sloti in slots)
                {
                    if (sloti.isUsed && sloti.itemData == item)
                    {
                        //si este slot tiene mas de lo que queremos quitar
                        if (sloti.amount > remainingAmount)
                        {
                            sloti.RemoveAmount(remainingAmount);
                            return;
                        }
                        else
                        {
                            remainingAmount -= sloti.amount;
                            sloti.RemoveAmount(sloti.amount);//vaciamos este slot
                            inventory.Remove(item);

                            sloti.itemData = null;
                            sloti.isUsed = false;
                            sloti.icon.sprite = null;

                            if (remainingAmount <= 0) return;
                        }
                    }

                }
            }

            else if (slot.isUsed && slot.itemData != null && slot.itemData == item)
            {

                bool deleted = slot.RemoveAmount(amount);
                Debug.Log(deleted);
                Debug.Log("Drop " + drop);
                if (drop) DropItem(item);
                if (deleted)
                {
                    inventory.Remove(item);

                    slot.SetAmount(1);//le pongo 1 para que cuando entre un item siempre tenga minimo 1
                    slot.itemData = null;
                    slot.isUsed = false;
                    slot.icon.sprite = null;
                }
            }
        }

        private void DropItem(ItemData item)
        {
            if (item.Prefab != null)
            {
                ItemGenerator.Instance.SpawnItem(item, pj.transform.position);
            }
        }

        public void Equip(ItemData item, Slot slot)
        {
            ItemType type = ItemType.Boots;//por si acaso
            Slot targ = null;
            if (item == null) return;
            PlayerStats playerStats = pj.GetComponent<PlayerStats>();



            switch (item.Type)
            {
                case ItemType.Hat:
                    //hat = item;
                    targ = _slotHat;
                    type = ItemType.Hat;
                    //Equipar en el slot de la cabeza
                    break;
                case ItemType.Chest:
                    //chest = item;
                    targ = _slotChest;
                    type = ItemType.Chest;
                    //Equipar en el slot de el pecho
                    break;
                case ItemType.Legs:
                    //legs = item;
                    targ = _slotLegs;
                    type = ItemType.Legs;
                    //Slot de las piernas...
                    break;
                case ItemType.Boots:
                    //boots = item;
                    targ = _slotBoots;
                    type = ItemType.Boots;
                    //Slot de las botas..
                    break;
                case ItemType.Gloves:
                    //gloves = item;
                    targ = _slotGloves;
                    type = ItemType.Gloves;
                    //Guantes
                    break;
                case ItemType.Consumable:
                    //hotConsumable = item;
                    targ = _slotHotConsumable;
                    type = ItemType.Consumable;
                    //Acceso rapido a algun consumible
                    break;
            }



            if (targ != null)
            {
                //si ya había algo equipado, lo devolvemos
                if (targ.isUsed)
                {
                    UnEquip(targ.itemData, targ);
                    //destruimos el objeto visual anterior (de la armor(
                    
                }

                int amnt = slot.amount;
                //quitamos el ítem del inventario
                RemoveItem(item, false, slot, amnt);
                List<StatModifier> modifiers = new List<StatModifier>();
                // Creamos un modificador, pongo -1 porque asi es infinito
                if (item.ATK > 0)
                {
                    StatModifier mod = new BasicStatModifier(StatType.Attack, actualValue => actualValue + (int)item.ATK);
                    playerStats.stats.Mediator.AddModifier(mod);
                    modifiers.Add(mod);
                    OnATKChanged?.Invoke(playerStats.stats.Attack);
                }
                if (item.DEF > 0)
                {
                    StatModifier mod = new BasicStatModifier(StatType.Defense, actualValue => actualValue + (int)item.DEF);
                    playerStats.stats.Mediator.AddModifier(mod);
                    modifiers.Add(mod);
                    OnDEFChanged?.Invoke(playerStats.stats.Defense);
                }
                if (item.ExtraMaxHP > 0)
                {
                    StatModifier mod = new BasicStatModifier(StatType.MaxHP, actualValue => actualValue + (int)item.ExtraMaxHP);
                    playerStats.stats.Mediator.AddModifier(mod);
                    modifiers.Add(mod);
                    OnMaxHpChanged?.Invoke(playerStats.stats.MaxHP);
                }
                if (item.ExtraMaxMP > 0)
                {
                    StatModifier mod = new BasicStatModifier(StatType.MaxMP, actualValue => actualValue + (int)item.ExtraMaxMP);
                    playerStats.stats.Mediator.AddModifier(mod);
                    modifiers.Add(mod);
                    OnMaxMpChanged?.Invoke(playerStats.stats.MaxMp);
                }
                Debug.Log(modifiers.Count);

                modsList[type] = modifiers;



                slot.itemData = null;
                slot.icon.sprite = null;
                slot.isUsed = false;
                targ.SetAmount(amnt);
                slot.SetAmount(0);
                targ.icon.sprite = item.Icon;
                targ.itemData = item;
                targ.isUsed = true;

            }
        }
        public void UnEquip(ItemData item, Slot slot)
        {
            ItemType type = ItemType.Boots;//por si acaso

            Debug.Log("QUITA");
            Slot targ = null;
            if (item == null) return;
            switch (item.Type)
            {
                case ItemType.Hat:
                    //hat = item;
                    targ = _slotHat;
                    type = ItemType.Hat;
                    //Equipar en el slot de la cabeza
                    break;
                case ItemType.Chest:
                    //chest = item;
                    targ = _slotChest;
                    type = ItemType.Chest;
                    //Equipar en el slot de el pecho
                    break;
                case ItemType.Legs:
                    //legs = item;
                    targ = _slotLegs;
                    type = ItemType.Legs;
                    //Slot de las piernas...
                    break;
                case ItemType.Boots:
                    //boots = item;
                    targ = _slotBoots;
                    type = ItemType.Boots;
                    //Slot de las botas..
                    break;
                case ItemType.Gloves:
                    //gloves = item;
                    targ = _slotGloves;
                    type = ItemType.Gloves;
                    //Guantes
                    break;
                case ItemType.Consumable:
                    //hotConsumable = item;
                    targ = _slotHotConsumable;
                    type = ItemType.Consumable;
                    //Acceso rapido a algun consumible
                    break;
            }

            if (targ != null)
            {
                //si ya había algo equipado, lo devolvemos
                if (targ.isUsed)
                {
                    PlayerStats ps = pj.GetComponent<PlayerStats>();
                    AddItem(targ.itemData, targ, targ.amount);
                    //cambiamos el objeto visual anterior (de la armor(
                    targ.SetAmount(0);
                    targ.icon.sprite = null;
                    targ.isUsed = false;
                    targ.itemData = null;

                    if (modsList.ContainsKey(type))
                    {
                        foreach (var mod in modsList[type])
                        {
                            mod.Dispose();
                        }
                        modsList.Remove(type);
                    }
                    OnATKChanged?.Invoke(ps.stats.Attack);
                    OnDEFChanged?.Invoke(ps.stats.Defense);
                    OnMaxHpChanged?.Invoke(ps.stats.MaxHP);
                    OnMaxMpChanged?.Invoke(ps.stats.MaxMp);

                }

            }
        }

        public List<float> HotbarItem()
        {
            if (_slotHotConsumable.itemData == null) return new List<float>();
            List<float> list = new List<float>();
            list.Add(_slotHotConsumable.itemData.HpRegen);
            list.Add(_slotHotConsumable.itemData.MpRegen);
            RemoveItem(_slotHotConsumable.itemData, false, _slotHotConsumable);
            if (_slotHotConsumable.amount < 0)
            {
                UnEquip(_slotHotConsumable.itemData, _slotHotConsumable);
            }
            return list;
        }
    }
}