using SR_MXM;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace SR_MXM
{
    public class InventoryItem : MonoBehaviour
    {
        public Image icon;
        [SerializeField] private TextMeshProUGUI amountTXT;
        private int amount = 1;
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
        public void RemoveAmount(int value)
        {
            amount -= value;
            RefreshCount();
        }

        private void RefreshCount()
        {
            if (amount > 1)
            {
                amountTXT.text = amount + "";
            }
        }
    }
}
