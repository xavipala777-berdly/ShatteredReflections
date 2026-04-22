using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class Item : MonoBehaviour
    {
        public ItemData data;
        private bool _isInRange;
        private SpriteRenderer _spriteRenderer;


        [SerializeField] private InputActionReference pickUp;

        private void Awake()
        {
            pickUp.action.started += PickUp;
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            _spriteRenderer.sprite = data.Icon;
        }

        public void Init(ItemData item)
        {
            _spriteRenderer.sprite = item.Icon;
            data = item;
        }

        private void PickUp(InputAction.CallbackContext context)
        {
            
            if (_isInRange)
            {
                if (data.Type == ItemType.Shape)
                {
                    
                    //decirle que cambie la shape actual por la otra
                }

                Destroy(gameObject);//De momento, se podria mirar de hacer una pool
                InventoryController.Instance.AddItem(data, null);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(other.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                _isInRange = true;
                UIPlayer.Instance.InsideItem(data, _isInRange);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                _isInRange = false;
                UIPlayer.Instance.InsideItem(data, _isInRange);
            }
        }

        private void OnDestroy()
        {

            pickUp.action.started -= PickUp;
        }
    }
}