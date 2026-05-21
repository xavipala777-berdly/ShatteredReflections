using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class Candle : MonoBehaviour, IAttackable, ICulleable
    {
        public static List<int> destroyedIds = new();
        public static int nextId = 0;
        public int id;

        private Rigidbody2D rb;
        private SpriteRenderer sr;

        [SerializeField] private Sprite fallingSprite;
        
        private bool falling = false;
        private bool ignoring = false;
        private Coroutine ignoringCoroutine;
        private Coroutine randomFallCoroutine;
        [SerializeField] private int minTime;
        [SerializeField] private int maxTime;
        [SerializeField] private LayerMask layers;
        [SerializeField] private float velocityDamageMultiplier;
        private bool isCulled = false;
        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = velocityDamageMultiplier;
        }

        private void Start()
        {
            //randomFallCoroutine = StartCoroutine(RandomFall());
        }

        private void ChangeCandleSprite()
        {
            if (fallingSprite != null) sr.sprite = fallingSprite;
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
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.AddForce(Vector2.down * velocityDamageMultiplier, ForceMode2D.Impulse);
            ignoringCoroutine = StartCoroutine(IgnoreProyectileCoroutine());
        }
        public bool CheckDestroyed()
        {
            id = nextId++;
            if (destroyedIds.Contains(id))
            {
                Destroy(gameObject);
                return true;
            }
            return false;
        }
        private IEnumerator RandomFall()
        {
            while (!falling) {
                yield return new WaitForSeconds(Random.Range(minTime, maxTime));
                RaycastHit2D hit = Physics2D.Raycast(transform.position+Vector3.down, Vector2.down, 30, layers);
                if (hit.transform.TryGetComponent<PlayerMovement>(out PlayerMovement pl))
                {
                    this.TakeDMG(0);
                }
            }
            randomFallCoroutine = null;
        }
        public void Die()
        {
            destroyedIds.Add(id);
            gameObject.SetActive(false);
        }

        public void ApplyEffect(ElementEffect effect) {}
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