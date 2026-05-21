using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Random= UnityEngine.Random;

namespace SR_MXM
{
    public class Chest : MonoBehaviour, IAttackable, ICulleable
    {
        public static List<int> openedIds = new();
        public static int nextId = 0;
        public int id;

        [SerializeField] private Sprite openedSprite;
        [SerializeField] private Sprite closedSprite;
        private bool opened = false;
        private Rigidbody2D rigidbody;
        private BoxCollider2D boxCollider;
        private CircleCollider2D openTrigger;
        private SpriteRenderer spriteRenderer;
        public List<ItemData> itemsData = new();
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
        public bool CheckOpened()
        {
            id = nextId++;
            if (openedIds.Contains(id))
            {
                opened = true;
                spriteRenderer.sprite = openedSprite;
                return true;
            }
            return false;
        }
        private void OpenChest()
        {
            if (opened) return;
            opened = true;
            openedIds.Add(id);
            spriteRenderer.sprite = openedSprite;
            foreach (ItemData item in itemsData)
            {
                ItemGenerator.Instance.SpawnItem(item, transform.position + new Vector3(Random.value-0.5f, 1, 0));
            }
        }

        public void ApplyEffect(ElementEffect effect) { }
        public void Die() { }

        public void addLoot(ItemData item)
        {
            itemsData.Add(item);
        }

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