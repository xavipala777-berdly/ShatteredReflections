using UnityEngine;


namespace SR_MXM
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private int _maxHp = 100;
        [SerializeField] private int _maxMp = 50;
        public int _hp;
        public int _mana;
        private PlayerMovement playerMovement;

        private void Awake()
        {
            playerMovement = GetComponent<PlayerMovement>();
        }
        void Start()
        {
            _hp = _maxHp;
            _mana = _maxMp;
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void ChangeSpeed(float amount)
        {
            playerMovement._speed += amount; 
        }

        public void RecieveDMG(int dmg)
        {
            _hp -= dmg;
            if( _hp <= 0)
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
        }

        private void Die()
        {
            //Aqui podria haber alguna animacion o algo?
            this.gameObject.SetActive(false);
        }
    }
}