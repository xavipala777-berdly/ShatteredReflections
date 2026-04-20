using UnityEngine;


namespace SR_MXM
{
    public class HauntingState : IState
    {
        private readonly EnemyController _enemy;
        private normalEnemy_SO _enemy_attributes;

        private float _timer;
        private HauntPhase _currentPhase;

      // lol mini especie de maquina de estados interna especifica para phantom (en realidad solo controla el flujo y orden xd)
        private enum HauntPhase
        {
            Vanishing,
            Appearing,
            Attacking,
            Waiting
        }

        public HauntingState(EnemyController enemy, normalEnemy_SO enemy_attributes)
        {
            _enemy = enemy;
            _enemy_attributes = enemy_attributes;
        }

        public void OnEnter()
        {
            _enemy.StopMoving();
            StartVanishing(); 
        }

        public void Update()
        {
          
            _timer -= Time.deltaTime;

        
            if (_timer <= 0f)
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
             
               // Vector3 directionPlayer = p 

                _enemy.transform.position = (new Vector3(player.position.x, player.position.y, _enemy.transform.position.z)) + (directionPlayer * 2);

                _enemy.FacePlayer();
                }
            }

            _enemy.SetAnimTrigger("Appear");

            
            _timer = 0.1f;
        }

        private void StartAttacking()
        {
            _currentPhase = HauntPhase.Attacking;
            _enemy.SetAnimTrigger("Attack");

           
            _timer = 0.5f;
        }

        private void StartWaiting()
        {
            _currentPhase = HauntPhase.Waiting;

            
            _timer = 1f;
        }
    }
}
