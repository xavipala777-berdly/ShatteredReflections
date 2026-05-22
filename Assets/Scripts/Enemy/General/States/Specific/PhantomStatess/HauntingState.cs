using UnityEngine;


namespace SR_MXM
{
    public class HauntingState : IState
    {
        private readonly EnemyController _enemy;
        private normalEnemy_SO _enemy_attributes;

        private float _timer;
        private HauntPhase _currentPhase;

        private SoundData _phantomDespawnSFX;
        private SoundData _phantomAttackSFX;
        private SoundData _phantomSpawnSFX;

      // lol mini especie de maquina de estados interna especifica para phantom (en realidad solo controla el flujo y orden xd)
        private enum HauntPhase
        {
            Vanishing,
            Appearing,
            Attacking,
            Waiting
        }

        public HauntingState(EnemyController enemy, normalEnemy_SO enemy_attributes, SoundData phantomDespawnSFX, SoundData phantomSpawnSFX, SoundData phantomAttackSFX)
        {
            _enemy = enemy;
            _enemy_attributes = enemy_attributes;
            _phantomAttackSFX = phantomAttackSFX;
            _phantomDespawnSFX = phantomDespawnSFX;
            _phantomSpawnSFX = phantomSpawnSFX;
        }

        public void OnEnter()
        {
            _enemy.StopMoving();
            StartVanishing(); 
        }

        public void Update()
        {
          
            _timer -= Time.deltaTime;

        
            if (_timer <= 0f && !_enemy.hasDied())
            {
                switch (_currentPhase)
                {
                    case HauntPhase.Vanishing:
                        StartAppearing();
                        break;
                    case HauntPhase.Appearing:
                        StartAttacking();
                        break;
                    case HauntPhase.Attacking:
                        StartWaiting();
                        break;
                    case HauntPhase.Waiting:
                        StartVanishing(); 
                        break;
                }
            }
        }

        public void FixedUpdate() { }

        public void OnExit() { }

     

        private void StartVanishing()
        {
            _currentPhase = HauntPhase.Vanishing;
            _enemy.SetAnimTrigger("Vanish");
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_phantomDespawnSFX).WithRandomPitch().Play();

            _timer = 0.1f;
        }

        private void StartAppearing()
        {
            _currentPhase = HauntPhase.Appearing;

            Transform player = _enemy.GetPlayerTransform();
          
            if (player != null)
            {
                if (player.TryGetComponent<PlayerMovement>(out PlayerMovement realPlayer))
                {
                    Vector3 directionPlayer = new Vector3(realPlayer._spdX, realPlayer._spdY, realPlayer.transform.position.z).normalized;
             
          

                _enemy.transform.position = (new Vector3(player.position.x, player.position.y, _enemy.transform.position.z)) + (directionPlayer * 2);

                _enemy.FacePlayer();
                }
            }

            _enemy.SetAnimTrigger("Appear");
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_phantomSpawnSFX).WithRandomPitch().Play();

            _timer = 0.1f;
        }

        private void StartAttacking()
        {
            _currentPhase = HauntPhase.Attacking;
            _enemy.SetAnimTrigger("Attack");
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_phantomAttackSFX).WithRandomPitch().Play();

            _timer = 0.5f;
        }

        private void StartWaiting()
        {
            _currentPhase = HauntPhase.Waiting;

            
            _timer = 1f;
        }
    }
}
