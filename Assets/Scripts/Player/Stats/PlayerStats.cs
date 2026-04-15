using UnityEngine;


namespace SR_MXM
{
    public class PlayerStats : MonoBehaviour
    {

        [Header("Base Settings")]
        [SerializeField] private BaseStats _baseStats;

        public Stats stats;
        private StatsMediator _mediator;

        public int _hp;
        public float _mana;
        private PlayerMovement playerMovement;

        [SerializeField] private Shake shakeCam;

        private void Awake()
        {
            playerMovement = GetComponent<PlayerMovement>();

            _mediator = new StatsMediator();
            stats = new Stats(_mediator, _baseStats);
        }
        void Start()
        {
            _hp = stats.MaxHP;
            _mana = stats.MaxMp;
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void ChangeSpeed(float amount)
        {
            playerMovement._speed += amount; 
        }
        
        public void RecieveDMG(int dmg , float knockback, Transform menace)
        {
            shakeCam.ScreenShake(Random.insideUnitSphere.normalized);
            _hp -= Mathf.RoundToInt((dmg * dmg) / (stats.Defense + dmg));
            UIPlayer.Instance.ChangeVisualHealth(_hp, _baseStats.MaxHP);
            playerMovement.KnockBack((transform.position - menace.position),knockback);
            if ( _hp <= 0)
            {
                _hp = 0;
                Die();
            }
        }

        public void ReduceMana(int reduction)
        {
            _mana -= reduction;
            if(_mana < 0)
            {
                _mana = 0;
            }
            UIPlayer.Instance.ChangeVisualMana(_mana, _baseStats.MaxMP);
        }

        public void RecoverMana(int recovery)
        {
            _mana += recovery;
            if (_mana > _baseStats.MaxMP)
            {
                _mana = _baseStats.MaxMP;
            }
            UIPlayer.Instance.ChangeVisualMana(_mana, _baseStats.MaxMP);
        }

        private void Die()
        {
            //Aqui podria haber alguna animacion o algo?
            this.gameObject.SetActive(false);
        }
    }


}