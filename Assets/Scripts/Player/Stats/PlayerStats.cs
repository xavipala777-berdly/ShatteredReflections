using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


namespace SR_MXM
{
    public class PlayerStats : MonoBehaviour
    {

        public static event Action<int, int> OnHealthChanged;
        public static event Action<float, float> OnManaChanged;

        [Header("Base Settings")]
        [SerializeField] private BaseStats _baseStats;

        public Stats stats;
        private StatsMediator _mediator;

        public int _hp;
        public float _mana;
        private PlayerMovement playerMovement;



        public float _iframeDuration = 1.0f;
        private bool isInvulnerable = false;
        private SpriteRenderer spriteRenderer;


        [SerializeField] private Shake shakeCam;

        private void Awake()
        {
            playerMovement = GetComponent<PlayerMovement>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            _mediator = new StatsMediator();
            stats = new Stats(_mediator, _baseStats);
        }
        void Start()
        {
            _hp = stats.MaxHP;
            _mana = stats.MaxMp;
        }


        public void ChangeSpeed(float amount)
        {
            playerMovement._speed += amount; 
        }
        
        public void RecieveDMG(int dmg , float knockback, Transform menace)
        {
            if (isInvulnerable) return;
            shakeCam.ScreenShake(Random.insideUnitSphere.normalized);
            float reduction = stats.Defense / (stats.Defense + 15f);//esta formula hace que se asegure de que nunca tengas 100% de defensa (puedes tener 100 de defensa pero no te cubre todo el daño basicamente)
            int finalDmg = Mathf.RoundToInt(dmg * (1 - reduction));//el -1 para tenerlo en 0. y que sea int nomas
            _hp -= Mathf.Max(1, finalDmg);//Asi siempre hacen daño igual
            OnHealthChanged?.Invoke(_hp, _baseStats.MaxHP);

            Vector2 knockbackDirection = Vector2.one;
            if (menace.position.x > transform.position.x)
                knockbackDirection.x *= -1;
            playerMovement.KnockBack(knockbackDirection, knockback);
            if ( _hp <= 0)
            {
                _hp = 0;
                Die();
            }

            StartCoroutine(IFrameCoroutine());
        }

        private IEnumerator IFrameCoroutine()
        {
            isInvulnerable = true;
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);

            yield return new WaitForSeconds(_iframeDuration);

            isInvulnerable = false;
            spriteRenderer.color = new Color(1, 1, 1, 1f);
        }

        public void ReduceMana(int reduction)
        {
            _mana -= reduction;
            if(_mana < 0)
            {
                _mana = 0;
            }
            OnManaChanged(_mana, _baseStats.MaxMP);
        }

        public void RecoverMana(int recovery)
        {
            _mana += recovery;
            if (_mana > _baseStats.MaxMP)
            {
                _mana = _baseStats.MaxMP;
            }
            OnManaChanged(_mana, _baseStats.MaxMP);
        }

        private void Die()
        {
            //Aqui podria haber alguna animacion o algo?
            this.gameObject.SetActive(false);
        }
    }


}