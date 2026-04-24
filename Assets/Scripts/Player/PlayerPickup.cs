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
        public Item dataHolder;//MALMALMAL

        private void Awake()
        {
            pickUp.action.started += PickUp;
            PlayerAttack.OnPreviousShape += EquipPreviousShape;//QUIZASMAl

        }
        private void PickUp(InputAction.CallbackContext context)
        {

            Collider2D[] items = Physics2D.OverlapCircleAll(transform.position, pickupRange, itemLayer);//El rango molaria añadirlo al SO
            Debug.Log("Items encontrados: " + items.Length);
            if (items.Length > 0)
            {
                if (items[0].TryGetComponent<Item>(out Item itemFirst))
                {
                    Debug.Log("Primer item: " +  itemFirst.data.Name + " " + itemFirst.data.Type);
                    if (itemFirst.data.Type == ItemType.Shape)
                    {
                        OnPickShape?.Invoke(itemFirst.data.Shape);
                        dataHolder = itemFirst;
                        Destroy(itemFirst.gameObject);
                        
                        return;
                    }
                    Destroy(itemFirst.gameObject);

                    InventoryController.Instance.AddItem(itemFirst.data, null);
                }

            }


        }
        //Con esta funcion pedimos la forma que teniamos equipada previamente, para dropearla.
        private void EquipPreviousShape(TypeSpell ty)
        {
            //dataHolder._ts = ty;
            //ItemData i = new ItemData(); DE MOMENTO ESTO ESTA MAL MAL MAL
            InventoryController.Instance.RemoveItem(dataHolder.data, true, null);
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