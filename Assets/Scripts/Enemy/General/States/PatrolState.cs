using UnityEngine;

namespace SR_MXM
{
    public class PatrolState : IState
    {
        private readonly EnemyController _enemy;

        private normalEnemy_SO _enemy_attributes;

        public PatrolState(EnemyController enemy, normalEnemy_SO enemy_attributes)
        {
            _enemy = enemy;
            _enemy_attributes = enemy_attributes;
        }

        public void OnEnter()
        {
            _enemy.SetAnimBool("IsWalking", true);
        }

        public void FixedUpdate()
        {

            if (_enemy.IsObstacleAhead() == true || _enemy.IsGroundAhead() == false)
            {
           
                _enemy.Flip();
            }

           

            _enemy.Move(_enemy_attributes.patrolSpeed);
        }

        public void Update() { }
        public void OnExit()
        {

            _enemy.SetAnimBool("IsWalking", false);
        }
    }
}
    