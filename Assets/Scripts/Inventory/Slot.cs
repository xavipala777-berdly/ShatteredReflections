using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SR_MXM
{
    public class Slot : MonoBehaviour, IPointerClickHandler
    {

        public bool isUsed;

        public SlotType type;

        public Image icon;
        [SerializeField] private TextMeshProUGUI amountTXT;
        public int amount = 1;
        public ItemData itemData;

        public void Init(ItemData newData)
        {
            itemData = newData;
            icon.sprite = itemData.Icon;
            amount = 1;
            RefreshCount();
        }

        public void AddAmount(int value)
        {
            amount += value;
            RefreshCount();
        }
        public void SetAmount(int value)
        {
            amount = value;
            RefreshCount();
        }
        public bool RemoveAmount(int value)
        {
            amount -= value;
            if (amount <= 0)
            {

                RefreshCount();
                return true;
            }
            RefreshCount();
            return false;
        }

        private void RefreshCount()
        {
            if (amount > 1)
            {
                amountTXT.text = amount + "";
            }
            else
            {
                amountTXT.text = "";
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("click detected");
            Slot s = GetComponent<Slot>();
            if (s.type != SlotType.INVENTORY)
            {
                InventoryController.Instance.UnEquip(itemData, s);

            }

            else if (eventData.button == PointerEventData.InputButton.Left)
            {
                InventoryController.Instance.Equip(itemData, s);//equipar en clic izq 
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                InventoryController.Instance.RemoveItem(itemData, true, s); //tirar en derecho
            }
        }


    }

    public enum SlotType
    {
        INVENTORY,
        HAT,
        CHEST,
        LEGS,
        BOOTS,
        GLOVES,
        CONSUM
    }
}