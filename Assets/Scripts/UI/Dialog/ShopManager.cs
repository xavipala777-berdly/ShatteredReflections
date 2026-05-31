using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    public class ShopManager : MonoBehaviour
    {
        [Header("UI General")]
        [SerializeField] private GameObject _shopPanel;
        [SerializeField] private Button _closeButton;

        [Header("Slots")]
        [SerializeField] private GameObject _slotPrefab; 
        [SerializeField] private Transform _slotsParent; 
        [SerializeField] private int _numberOfSlots = 3; 

        [Header("Shop Data")]
        [SerializeField] private List<ItemData> _allPossibleItems;

        [Header("Sound")]
        [SerializeField] private SoundData _openSFX;

        private List<ShopSlotUI> _activeSlots = new List<ShopSlotUI>();

        private bool alreadyRolled = false;

        private void Awake()
        {
            if (_closeButton != null)
                _closeButton.onClick.AddListener(CloseShop);
        }

        public void OpenShop()
        {
            if (_shopPanel == null) return;
            //PlayerAttack.LockShoot(true);
            _shopPanel.SetActive(true);
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_openSFX).WithRandomPitch().Play();
            LoadShopItems();
        }

        public void CloseShop()
        {
            //PlayerAttack.LockShoot(false);
            _shopPanel.SetActive(false);
            Cursor.visible = false;
        }

        private void LoadShopItems()
        {
            if (alreadyRolled) return;
            foreach (Transform child in _slotsParent)
            {
                Destroy(child.gameObject);
            }
            _activeSlots.Clear();

        
            if (_slotPrefab == null || _slotsParent == null || _allPossibleItems.Count == 0)
            {
                Debug.LogError("Faltan referencias en el ShopManager");
                return;
            }

  
            List<ItemData> availableItems = new List<ItemData>(_allPossibleItems);

       
            for (int i = 0; i < _numberOfSlots; i++)
            {
                if (availableItems.Count == 0) break;

            
                GameObject newSlotObj = Instantiate(_slotPrefab, _slotsParent);
                ShopSlotUI slotScript = newSlotObj.GetComponent<ShopSlotUI>();

                if (slotScript != null)
                {
                
                    int randomIndex = Random.Range(0, availableItems.Count);
                    ItemData randomItem = availableItems[randomIndex];

             
                    slotScript.Setup(randomItem, this);
                    availableItems.RemoveAt(randomIndex);
                    _activeSlots.Add(slotScript);
                }
            }
            alreadyRolled = true;
        }

        public void TryBuyItem(ItemData item)
        {
            if (GameManager._instance != null && GameManager._instance.SpendShards(item.Price))
            {
                Debug.Log("Comprado: " + item.Name);

                if (InventoryController.Instance != null && InventoryController.Instance.InventoryFull() == false)
                {
                    InventoryController.Instance.AddItem(item,null);
                }
                else
                {
                    Debug.Log("Inventory Full");
                }
                
            }
        }
    }
}