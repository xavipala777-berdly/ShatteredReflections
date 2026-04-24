using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class Item : MonoBehaviour
    {
        public static event Action<ItemData, bool> OnEnterItem;


        public ItemData data;
        private bool _isInRange;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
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

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(other.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                _isInRange = true;
                OnEnterItem?.Invoke(data, _isInRange);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                _isInRange = false;
                OnEnterItem?.Invoke(data, _isInRange);
            }
        }
    }
}