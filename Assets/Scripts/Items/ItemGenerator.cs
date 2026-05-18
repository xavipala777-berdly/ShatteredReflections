using NUnit.Framework;
using SR_MXM;
using System.Collections.Generic;
using UnityEngine;


namespace SR_MXM
{
    public class ItemGenerator : MonoBehaviour
    {
        public static ItemGenerator Instance;

        private Pool _poolItems;

        [SerializeField] private GameObject _prefabItem;

        [SerializeField] public List<ItemData> _avaiableItems { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _poolItems = new Pool(_prefabItem, 15, true);

        }

        public void SpawnItem(ItemData it, Vector3 pos)
        {
            Debug.Log("Drop:" + it.Name);
            Item i = _poolItems.Get().GetComponentInChildren<Item>();
            if (i == null) return;
            i.transform.position = pos;
            if(it == null)
            {
                i.Init(_avaiableItems[Random.Range(0, _avaiableItems.Count)]);
                return;
            }
            
            i.Init(it);
        }

    }
}
