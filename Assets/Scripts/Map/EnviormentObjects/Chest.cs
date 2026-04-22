using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace SR_MXM
{
    public class Chest : MonoBehaviour, IAttackable
    {
        [SerializeField] private Sprite openedSprite;
        [SerializeField] private Sprite closedSprite;
        private Rigidbody2D rigidbody;
        private BoxCollider2D boxCollider;
        private CircleCollider2D openTrigger;
        private SpriteRenderer spriteRenderer;
        private List<ItemData> itemData;
        [SerializeField] private InputActionReference pickupInput;
        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            openTrigger = GetComponent<CircleCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = closedSprite;
        }
        public void Open(InputAction.CallbackContext context)
        {
            spriteRenderer.sprite = openedSprite;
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
            throw new NotImplementedException();
        }
        public void ApplyEffect(ElementEffect effect) { }
        public void Die() { }
    }
}