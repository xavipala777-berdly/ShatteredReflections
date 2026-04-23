using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace SR_MXM
{
    public class Chest : MonoBehaviour, IAttackable, ICulleable
    {
        [SerializeField] private Sprite openedSprite;
        [SerializeField] private Sprite closedSprite;
        private Rigidbody2D rigidbody;
        private BoxCollider2D boxCollider;
        private CircleCollider2D openTrigger;
        private SpriteRenderer spriteRenderer;
        private List<ItemData> itemData;
        [SerializeField] private InputActionReference pickupInput;
        private bool culled;
        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            openTrigger = GetComponentInChildren<CircleCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = closedSprite;
        }
        public void Open(InputAction.CallbackContext context)
        {
            OpenChest();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox")) {
                pickupInput.action.started += Open;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                pickupInput.action.started -= Open;
            }
        }

        public void TakeDMG(int dmg)
        {
            OpenChest();
        }

        private void OpenChest()
        {
            spriteRenderer.sprite = openedSprite;
        }

        public void ApplyEffect(ElementEffect effect) { }
        public void Die() { }

        public bool getCulled()
        {
            return culled;
        }
        public void setCulled(bool culled)
        {
            this.culled = culled;
        }

    }
}