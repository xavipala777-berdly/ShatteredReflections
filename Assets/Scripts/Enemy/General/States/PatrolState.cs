using UnityEngine;

namespace SR_MXM
{
    public class PatrolState : IState
    {
        private readonly EnemyController _enemy;

        public PatrolState(EnemyController enemy)
        {
            _enemy = enemy;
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


            _enemy.Move(_enemy.patrolSpeed);
        }

        public void Update() { }
        public void OnExit()
        {

            _enemy.SetAnimBool("IsWalking", false);
        }
    }
}
    