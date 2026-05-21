using UnityEngine;

namespace SR_MXM
{
    public class AttackState : IState
    {
        private readonly EnemyController _enemy;
        private float _attackDuration;
        private float _timer;
        private SoundData _cavebentAttackSFX;

        public AttackState(EnemyController enemy, float duration, normalEnemy_SO enemy_attributes, SoundData cavebentAttackSFX)
        {
            _enemy = enemy;
            _attackDuration = duration;
            _cavebentAttackSFX = cavebentAttackSFX;

        }

        public void OnEnter()
        {
            _timer = 0f;
            _enemy.StopMoving();
            _enemy.FacePlayer();


            _enemy.SetAnimTrigger("attack");
            if (_enemy.GetType() == EnemyType.CAVEBENT)
            {
                SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_cavebentAttackSFX).WithRandomPitch().Play();
            }else if (_enemy.GetType() == EnemyType.DAVID)
            {
                //SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_cavebentAttackSFX).WithRandomPitch().Play();
            }
            
        }

        public void Update()
        {
            _timer = _timer + Time.deltaTime;
        }

        public void OnExit()
        {
           
            
        }

        public bool IsFinished()
        {
            if (_timer >= _attackDuration)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void FixedUpdate() { }
    }
}
   