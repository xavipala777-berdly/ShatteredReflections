using UnityEngine;


using UnityEngine.UI;
using TMPro;

namespace SR_MXM
{
    public class ShopSlotUI : MonoBehaviour
    {
        [SerializeField] private Image _itemIcon;
        [SerializeField] private TextMeshProUGUI _itemName;
        [SerializeField] private TextMeshProUGUI _itemPrice;
        [SerializeField] private Button _buyButton;

        private ItemData _currentItem;
        private ShopManager _shopManager;

        public void Setup(ItemData item, ShopManager manager)
        {
            _currentItem = item;
            _shopManager = manager;

            _itemIcon.sprite = item.Icon;
            _itemName.text = item.Name;
            _itemPrice.text = item.Price + " Shards";

      
            _buyButton.onClick.RemoveAllListeners();
            _buyButton.onClick.AddListener(OnBuyClicked);
        }

        private void OnBuyClicked()
        {
            _shopManager.TryBuyItem(_currentItem);
        }
    }
}