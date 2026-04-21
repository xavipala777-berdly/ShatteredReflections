using UnityEngine;

namespace SR_MXM
{
    public class IdleState : IState
    {
        private readonly EnemyController _enemy;

        public IdleState(EnemyController enemy)
        {
            _enemy = enemy;
        }

        public void OnEnter()
        {
            
            _enemy.StopMoving();

           
            _enemy.SetAnimBool("IsWaiting", true);
        }

        public void Update()
        {
           
        }

        public void FixedUpdate() { }

        public void OnExit()
        {
          
            _enemy.SetAnimBool("IsWaiting", false);
        }
    }
}