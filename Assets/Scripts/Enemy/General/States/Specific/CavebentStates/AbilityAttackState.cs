using PrimeTween;
using UnityEngine;


namespace SR_MXM
{
    public class HabilityAttackState : IState
    {
        private readonly EnemyController _enemy;
        private float _timer;
        private bool _hasJumped;
        private float _prepTime = 2f;

        public HabilityAttackState(EnemyController enemy)
        {
            _enemy = enemy;
        }

        public void OnEnter()
        {
            _timer = 0f;
            _hasJumped = false;

            _enemy.StopMoving();
            _enemy.SetAnimBool("IsWalking", false);
            _enemy.FacePlayer();
        }

        public void Update()
        {
           
            _timer += Time.deltaTime;

            if (_timer >= _prepTime && !_hasJumped)
            {
                _enemy.JumpTowardsPlayer();
                _hasJumped = true;
            }
        }

        public void FixedUpdate() { }

        public void OnExit()
        {
            _enemy.ResetGravity();
      
            _enemy.ResetHabilityTimer();
        }

        public bool IsFinished()
        {
            return _hasJumped && (_timer > _prepTime + 0.2f) && _enemy.getGrounded();
        }
    }
}