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
        public ItemData currentShapeData;
        [SerializeField] private ItemData initialShapeData;
        [SerializeField] private ItemData spawnShapeData;//////////////////////TEST (spawnear un item que a elegir desde el inspector de unity)
        [Header("Sounds")]
        [SerializeField] private SoundData pickUpSFX;

        /////////////CHEATS

        [SerializeField] private InputActionReference cheatInventory;
        private void CheatInventory(InputAction.CallbackContext context)
        {
            Debug.Log("input");
            InventoryController.Instance.CheatOP();
            GameManager._instance.YummersShards();
        }
        /////////////CHEATS

        private void Awake()
        {
            pickUp.action.started += PickUp;
            cheatInventory.action.started += CheatInventory;
            currentShapeData = initialShapeData;

        }

        

        void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            { //////////////////////////////////////TESTING (spawnear un item que a elegir desde el inspector de unity)
                ItemGenerator.Instance.SpawnItem(spawnShapeData, transform.position);
            }
        }
        private bool InventoryIsFull()
        {
            return InventoryController.Instance.InventoryFull();
        }

        //Intentar recoger un item
        private void PickUp(InputAction.CallbackContext context)
        {
            if (InventoryIsFull()) return;
            Collider2D[] items = Physics2D.OverlapCircleAll(transform.position, pickupRange, itemLayer);//El rango molaria añadirlo al SO
            if (items.Length > 0)
            {
                //Intentamos recoger un item que esté en rango
                if (items[0].TryGetComponent<Item>(out Item itemFirst))
                {
                    //Si es una forma de hechizo, dropeamos la actual y nos equipamos la del suelo
                    if (itemFirst.data.Type == ItemType.Shape)
                    {
                        if (currentShapeData != null)
                        {
                            ItemGenerator.Instance.SpawnItem(currentShapeData, transform.position);
                        }
                        currentShapeData = itemFirst.data;
                        OnPickShape?.Invoke(itemFirst.data.Shape);

                        itemFirst.Picked();
                        
                        return;
                    }
                    else
                    {
                        SoundManager.instance.CreateSound().WithSoundData(pickUpSFX).WithRandomPitch().WithPosition(transform.position).Play();
                    }
                    //Añadimos al inventario
                        itemFirst.Picked();

                    InventoryController.Instance.AddItem(itemFirst.data, null);
                }

            }


        }

        public void LoadShapeFromSave(ItemData itemdata)
        {
            currentShapeData = itemdata;
            OnPickShape?.Invoke(itemdata.Shape);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
        private void OnDisable()
        {
            pickUp.action.started -= PickUp;
            cheatInventory.action.started -= CheatInventory;
        }
    }
}