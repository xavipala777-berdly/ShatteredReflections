using UnityEngine;

namespace SR_MXM
{
    public class ChaseState : IState //cada Estat es una classe amb l'interficie IState (no son monobehaviour)
    {
        //L'Interficie IState compta amb les funcions OnEnter, Update, FixedUpdate, OnExit

        private EnemyController _enemy;

        private normalEnemy_SO _enemy_attributes;


        public ChaseState(EnemyController enemy, normalEnemy_SO enemy_attributes) //a cada estat hi ha un constructor per passar atributs i referències
        {
            _enemy = enemy;
            _enemy_attributes = enemy_attributes;
            
        }
       
        public void OnEnter() //comprotament quan entra a l'estat
        {
            _enemy.SetAnimBool("IsWalking", true);
            _enemy.FacePlayer();
        }

        public void FixedUpdate() //comportament durant l'estat (update i fixedupdate)
        {
         
            if (!_enemy.hasDied())
            {
                _enemy.FacePlayer();

                _enemy.Move(_enemy_attributes.chaseSpeed);

                bool hayObstaculo = (_enemy.IsObstacleAhead() == true);

                if ((hayObstaculo) && _enemy.getGrounded() == true)
                {
                    _enemy.Jump();
                }
            }
          
        }

        public void Update() { }
        public void OnExit() //comportament quan surt de l'estat
        {

            _enemy.SetAnimBool("IsWalking", false);
        }
    }
}