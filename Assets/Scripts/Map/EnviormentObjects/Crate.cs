using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM
{
    public class Crate : MonoBehaviour, IAttackable, ICulleable
    {
        public static List<int> destroyedIds = new();
        public static int lastId = 0;
        public int id;


        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;

        [SerializeField] private List<Sprite> breakingSprites;

        private int health;
        [SerializeField] private int maxHealth;
        [SerializeField] private float velocityDamageMultiplier;
        
        private bool isCulled = false;
        private ItemData containingItem;
        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            health = maxHealth;
        }

        private void ChangeCrateSprite()
        {
            if (maxHealth <= 0) return;
            float porcentaje = (float)health / maxHealth;
            porcentaje = Math.Clamp(porcentaje, 0f, 1f);
            float t = 1f - porcentaje;
            int index = (int)(t * (breakingSprites.Count - 1));
            spriteRenderer.sprite = breakingSprites[index];
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Cuando una caja colisione con algo, si su velocidad de caida es mayor que 5 se autoinflingirá daño
            
            if (collision.relativeVelocity.y > 2.5 && rb.linearVelocityY < -2)
            {
                // La caja inflinge el doble de daño de su velocidad de caida si impacta contra un objeto atacable
                if (collision.transform.TryGetComponent<IAttackable>(out IAttackable attackable)) attackable.TakeDMG((int)(collision.relativeVelocity.y * velocityDamageMultiplier));
                if (collision.transform.TryGetComponent<PlayerStats>(out PlayerStats player)) player.RecieveDMG((int)(collision.relativeVelocity.y * velocityDamageMultiplier), 0, transform);
                // La caja recive el triple de daño de su velocidad de caida
                this.TakeDMG((int)(collision.relativeVelocity.y * (velocityDamageMultiplier * .25f)));
            }
        }
        public void addLoot(ItemData item)
        {
            containingItem = item;
        }
        public void TakeDMG(int dmg)
        {
            health -= dmg;
            ChangeCrateSprite();
            if (health < 0)
            {
                Die();
            }
        }
        public bool CheckDestroyed()
        {
            id = lastId++;
            if (destroyedIds.Contains(id))
            {
                Destroy(gameObject);
                return true;
            }
            return false;
        }
        public void Die()
        {
            destroyedIds.Add(id);
            if (containingItem != null)
            {
                ItemGenerator.Instance.SpawnItem(containingItem, transform.position);
            }
            gameObject.SetActive(false);
        }

        public void ApplyEffect(ElementEffect effect)
        {
            effect.Apply(this);
        }

        public void setCulled(bool culled)
        {
            isCulled = culled;
        }

        public bool getCulled()
        {
            return isCulled;
        }
    }
}
