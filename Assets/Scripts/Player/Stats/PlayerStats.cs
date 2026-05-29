using PrimeTween;
using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


namespace SR_MXM
{
    [DefaultExecutionOrder(-1)]
    public class PlayerStats : MonoBehaviour
    {

        public static event Action<int, int> OnHealthChanged;
        public static event Action<float, float> OnManaChanged;
        public static event Action OnPLayerDead;

        [Header("Base Settings")]
        [SerializeField] public BaseStats _baseStats;

        public Stats stats;
        private StatsMediator _mediator;

        public int _hp;
        public float _mana;
        private PlayerMovement playerMovement;



        public float _iframeDuration = 1.0f;
        private bool isInvulnerable = false;
        private SpriteRenderer spriteRenderer;

        private Animator _animator;

        [SerializeField] private Shake shakeCam;
        [SerializeField] private SoundData hitAudio;

        private void Awake()
        {
            playerMovement = GetComponent<PlayerMovement>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            _mediator = new StatsMediator();
            stats = new Stats(_mediator, _baseStats);
            InventoryController.OnMaxHpChanged += ChangeMaxHp;
            InventoryController.OnMaxMpChanged += ChangeMaxMp;
            _animator = gameObject.GetComponent<Animator>();
        }
        void Start()
        {
            _hp = stats.MaxHP;
            _mana = stats.MaxMp;
            OnHealthChanged?.Invoke(_hp, stats.MaxHP);
            OnManaChanged?.Invoke(_mana, stats.MaxMp);
        }

        //Cambiar la vida maxima
        private void ChangeMaxHp(int newMax)
        {
            if (_hp > newMax)
            {
                _hp = newMax;
            }
            OnHealthChanged?.Invoke(_hp, newMax);
        }

        //Cambiar el mana maximo
        private void ChangeMaxMp(float newMax)
        {
            if(_mana > newMax)
            {
                _mana = newMax;
            }
            OnManaChanged?.Invoke(_mana, newMax);
        }

        //Canviar velocitat
        public void ChangeSpeed(float amount)
        {
            playerMovement._speed += amount; 
        }
        
        //Recibir daño
        public void RecieveDMG(int dmg , float knockback, Transform menace)
        {
            if (isInvulnerable) return;
            shakeCam.ScreenShake(Random.insideUnitSphere.normalized);
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(hitAudio).WithRandomPitch().Play();
            float reduction = stats.Defense / (stats.Defense + 15f);//esta formula hace que se asegure de que nunca tengas 100% de defensa (puedes tener 100 de defensa pero no te cubre todo el daño basicamente)
            int finalDmg = Mathf.RoundToInt(dmg * (1 - reduction));//el -1 para tenerlo en 0. y que sea int nomas
            _hp -= Mathf.Max(1, finalDmg);//Asi siempre hacen daño igual
            OnHealthChanged?.Invoke(_hp, stats.MaxHP);

            Vector2 knockbackDirection = Vector2.one;
            if (menace.position.x > transform.position.x) knockbackDirection.x *= -1;//Definimos si va a ir hacia la izquierda o derecha
            playerMovement.KnockBack(knockbackDirection, knockback);
            if ( _hp <= 0)
            {
                _hp = 0;
                Die();
            }
            _animator.SetTrigger("Hurt");
            StartCoroutine(IFrameCoroutine());
        }////SONIDO DAÑO


        //Iframes
        private IEnumerator IFrameCoroutine()
        {
            isInvulnerable = true;
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);

            yield return new WaitForSeconds(_iframeDuration);

            isInvulnerable = false;
            spriteRenderer.color = new Color(1, 1, 1, 1f);
        }

        //Reducir el mana
        public void ReduceMana(int reduction)
        {
            _mana -= reduction;
            if(_mana < 0)
            {
                _mana = 0;
            }
            OnManaChanged(_mana, stats.MaxMp);
        }

        //Recuperar mana
        public void RecoverMana(int recovery)
        {
            _mana += recovery;
            if (_mana > stats.MaxMp)
            {
                _mana = stats.MaxMp;
            }
            OnManaChanged(_mana, stats.MaxMp);
        }

        //Recuperar vida
        public void RecoverHealth(int recovery)
        {
            _hp += recovery;
            if (_hp > stats.MaxHP)
            {
                _hp = stats.MaxHP;
            }
            OnHealthChanged(_hp, stats.MaxHP);
        }

        public void ManaHealthChangeManual(int hp, float mana)
        {
            OnManaChanged(_mana, stats.MaxMp);
            OnHealthChanged(_hp, stats.MaxHP);
        }

        //Morir
        private void Die()
        {
            OnPLayerDead?.Invoke();
            _animator.SetBool("Die", true);
            
            this.gameObject.SetActive(false);
            GameManager._instance.LoadAdditiveScene("GameOver");
        }

        public void RecoverMaxHealth()
        {
            _hp = stats.MaxHP;
            OnHealthChanged(_hp, stats.MaxHP);
        }
    }
}