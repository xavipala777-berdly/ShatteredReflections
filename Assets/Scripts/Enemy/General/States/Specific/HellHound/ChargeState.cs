using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

namespace SR_MXM
{
    public class ChargeState : IState
    {
        private readonly EnemyController _enemy;
        private normalEnemy_SO _attributes;
        private float _chargeSpeedMultiplier;

        private float _maxChargeTime = 4f; 
        private float _currentChargeTime;
        private SoundData _hellhoundAttackSFX;

        public ChargeState(EnemyController enemy, normalEnemy_SO attributes, float speedMultiplier, SoundData hellhoundAttackSFX)
        {
            _enemy = enemy;
            _attributes = attributes;
            _chargeSpeedMultiplier = speedMultiplier;
            _hellhoundAttackSFX = hellhoundAttackSFX;
        }

        public void OnEnter()
        {
            if (!_enemy.hasDied())
            {
                _enemy.ChangeSpeed(_chargeSpeedMultiplier);
                //aqui habria que añadir la multiplicacion de daño si se quiere poner
                SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_hellhoundAttackSFX).WithRandomPitch().Play();
                _enemy.SetAnimBool("IsWalking", true);
            }
         


            _currentChargeTime = 0f;
        }

        public void Update()
        {
            _currentChargeTime += Time.deltaTime;
        }

        public void FixedUpdate()
        {
            _enemy.Move(_attributes.chaseSpeed);
        }

        public void OnExit()
        {
            _enemy.StopMoving();
            _enemy.ReturnToNormalSpeed();
           
        }

        public bool HasHitObstacle()
        {
         
            if (_enemy.IsObstacleAhead() || !_enemy.IsGroundAhead() || _currentChargeTime >= _maxChargeTime)
            {
                return true; 
            }

            
            return false;
        }
    }
}