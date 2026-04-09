using UnityEngine;

namespace SR_MXM
{
    public class ChaseState : IState
    {
        private readonly EnemyController _enemy;

        private normalEnemy_SO _enemy_attributes;

        public ChaseState(EnemyController enemy, normalEnemy_SO enemy_attributes)
        {
            _enemy = enemy;
            _enemy_attributes = enemy_attributes;
            
        }

        public void OnEnter()
        {
            _enemy.SetAnimBool("IsWalking", true);
            Debug.Log("MUUUUUUUUU");
        }

        public void FixedUpdate()
        {
         
            _enemy.FacePlayer();

         
            _enemy.Move(_enemy_attributes.chaseSpeed);

          

            bool hayAgujero = (_enemy.IsGroundAhead() == false);
            bool hayObstaculo = (_enemy.IsObstacleAhead() == true);

            if ((hayAgujero || hayObstaculo) && _enemy.isGrounded == true)
            {
                _enemy.Jump();
            }
        }

        public void Update() { }
        public void OnExit()
        {

            _enemy.SetAnimBool("IsWalking", false);
        }
    }
}