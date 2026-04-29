using System;
using UnityEngine;
using UnityEngine.InputSystem;


namespace SR_MXM
{
    public class PlayerPickup : MonoBehaviour
    {
        [SerializeField] private LayerMask itemLayer;
        [SerializeField] private float pickupRange;
        [SerializeField] private InputActionReference pickUp;
        public static Action<TypeSpell> OnPickShape;
        private ItemData currentShapeData;
        [SerializeField] private ItemData initialShapeData;
        [SerializeField] private ItemData spawnShapeData;//////////////////////TEST
        private void Awake()
        {
            pickUp.action.started += PickUp;
            currentShapeData = initialShapeData;

        }

        void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            { //////////////////////////////////////TESTING
                ItemGenerator.Instance.SpawnItem(spawnShapeData, transform);
            }
        }
        private bool InventoryIsFull()
        {
            return InventoryController.Instance.InventoryFull();
        }
        private void PickUp(InputAction.CallbackContext context)
        {
            if (InventoryIsFull()) return;
            Collider2D[] items = Physics2D.OverlapCircleAll(transform.position, pickupRange, itemLayer);//El rango molaria añadirlo al SO
            Debug.Log("Items encontrados: " + items.Length);
            if (items.Length > 0)
            {
                if (items[0].TryGetComponent<Item>(out Item itemFirst))
                {
                    Debug.Log("Primer item: " +  itemFirst.data.Name + " " + itemFirst.data.Type);
                    if (itemFirst.data.Type == ItemType.Shape)
                    {
                        if (currentShapeData != null)
                        {
                            ItemGenerator.Instance.SpawnItem(currentShapeData, transform);
                        }
                        currentShapeData = itemFirst.data;
                        OnPickShape?.Invoke(itemFirst.data.Shape);

                        itemFirst.Picked();
                        
                        return;
                    }
                    itemFirst.Picked();

                    InventoryController.Instance.AddItem(itemFirst.data, null);
                }

            }


        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
        private void OnDisable()
        {
            pickUp.action.started -= PickUp;
        }
    }
}