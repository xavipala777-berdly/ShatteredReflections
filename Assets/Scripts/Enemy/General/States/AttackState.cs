using UnityEngine;

namespace SR_MXM
{
    public class AttackState : IState
    {
        private readonly EnemyController _enemy;
        private float _attackDuration;
        private float _timer;
        private SoundData _cavebentAttackSFX;
        private SoundData _davidAttackSFX;

        private float _soundDelay;
        private bool _soundPlayed;

        public AttackState(EnemyController enemy, float duration, normalEnemy_SO enemy_attributes, SoundData cavebentAttackSFX, SoundData davidAttackSFX)
        {
            _enemy = enemy;
            _attackDuration = duration;
            _cavebentAttackSFX = cavebentAttackSFX;
            _davidAttackSFX = davidAttackSFX;

        }

        public void OnEnter()
        {
            _timer = 0f;
            _enemy.StopMoving();
            _enemy.FacePlayer();
            _soundPlayed = false;

            _enemy.SetAnimTrigger("attack");
            if (_enemy.GetType() == EnemyType.CAVEBENT)
            {
                _soundDelay = 1.0f; 
            }
            else if (_enemy.GetType() == EnemyType.DAVID)
            {
                _soundDelay = 0.5f; 
            }
            else
            {
                _soundDelay = 0f; 
            }

        }

        public void Update()
        {
            _timer = _timer + Time.deltaTime;

            if (!_soundPlayed && _timer >= _soundDelay)
            {
                PlayAttackSound();
            }
        }

        private void PlayAttackSound()
        {
            _soundPlayed = true;

            if (_enemy.GetType() == EnemyType.CAVEBENT)
            {
                SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_cavebentAttackSFX).WithRandomPitch().Play();
            }
            else if (_enemy.GetType() == EnemyType.DAVID)
            {
                SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_davidAttackSFX).WithRandomPitch().Play();
            }
        }

        public void OnExit()
        {

            _enemy.FacePlayer();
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
   