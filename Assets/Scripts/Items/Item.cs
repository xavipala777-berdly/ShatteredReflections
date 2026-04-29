using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class Item : MonoBehaviour, IPooledObject

    {
        public static event Action<ItemData, bool> OnEnterItem;

        public ItemData data;
        private bool _isInRange;
        private SpriteRenderer _spriteRenderer;
        private IPoolable _pool;

        public Stats stats;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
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
        public void Picked()
        {
            if (_pool != null)
            {
                _pool.Return(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
        }

        public void OnReturned()
        {
            gameObject.SetActive(false);
        }

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }
    }
}