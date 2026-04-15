using System.Collections;
using UnityEngine;

namespace SR_MXM
{
    public class Candle : MonoBehaviour, IAttackable
    {
        private Rigidbody2D rigidbody;
        private SpriteRenderer spriteRenderer;

        [SerializeField] private Sprite fallingSprite;
        
        private bool falling = false;
        private bool ignoring = false;
        private Coroutine ignoringCoroutine;
        [SerializeField] private float velocityDamageMultiplier;
        
        void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
            rigidbody.gravityScale = velocityDamageMultiplier;
        }

        private void ChangeCandleSprite()
        {
            if (fallingSprite != null) spriteRenderer.sprite = fallingSprite;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (falling && !ignoring)
            {
                if (collision.transform.TryGetComponent<IAttackable>(out IAttackable attackable)) attackable.TakeDMG((int)(collision.relativeVelocity.y * velocityDamageMultiplier));
                if (collision.transform.TryGetComponent<PlayerStats>(out PlayerStats player)) player.RecieveDMG((int)(collision.relativeVelocity.y * velocityDamageMultiplier), 0, transform);
                Die();
            }
        }

        private IEnumerator IgnoreProyectileCoroutine()
        {
            ignoring = true;
            yield return new WaitForSeconds(0.15f);
            ignoring = false;
            ignoringCoroutine = null;
        }
        public void TakeDMG(int dmg)
        {
            if (falling) return;
            falling = true;
            ChangeCandleSprite();
            rigidbody.bodyType = RigidbodyType2D.Dynamic;
            rigidbody.AddForce(Vector2.down * velocityDamageMultiplier, ForceMode2D.Impulse);
            ignoringCoroutine = StartCoroutine(IgnoreProyectileCoroutine());
        }
        public void Die()
        {
            gameObject.SetActive(false);
        }

        public void ApplyEffect(ElementEffect effect) {}
    }
}