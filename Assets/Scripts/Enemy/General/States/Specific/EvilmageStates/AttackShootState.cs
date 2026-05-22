using UnityEngine;

using System.Collections;
using System.Collections.Generic;

using UnityEngine.InputSystem;

using static UnityEngine.RuleTile.TilingRuleOutput;
using Transform = UnityEngine.Transform;
using UnityEngine.Rendering;
using Unity.VisualScripting;

namespace SR_MXM
{
    public class AttackShootState : IState
    {
        private readonly EnemyController _enemy;
        private float _shootInterval;
        private float _lastShootTime = -100f;

        private Pool _poolEvil;
        private Transform _enemyPos;
        private Transform _playerPos;

        private SoundData shootSFX;

        public AttackShootState(EnemyController enemy, float interval, normalEnemy_SO enemy_attributes, Transform enemyPos, Transform playerPos, Pool projectilePool, SoundData mageShootSFX)
        {
            _enemy = enemy;
            _shootInterval = interval;
            _enemyPos = enemyPos;
            _playerPos = playerPos;
            _poolEvil = projectilePool;
            shootSFX = mageShootSFX;
        }

        public void OnEnter()
        {
            _enemy.StopMoving();
            _enemy.SetAnimBool("IsWalking", false);
        }

        public void Update()
        {
            _enemy.FacePlayer();

     
            _playerPos = _enemy.GetPlayerTransform();

      
            if (Time.time >= _lastShootTime + _shootInterval)
            {
              
                if (_playerPos != null )
                {
                    PerformShoot();
                }
            }
        }

        private void PerformShoot()
        {

            if (!_enemy.hasDied())
            {

                _enemy.SetAnimTrigger("attack");

                evilProjectile s = _poolEvil.Get().GetComponent<evilProjectile>();
                s.Init();
                s.Shoot(_enemyPos.position, _playerPos.position);
                SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(shootSFX).WithRandomPitch().Play();
            }
          

          
            _lastShootTime = Time.time;
        }

        public void OnExit()
        {
        }

        public bool IsFinished()
        {
            return _enemy.CannotSeePlayer();
        }

        public void FixedUpdate() { }
    }
}