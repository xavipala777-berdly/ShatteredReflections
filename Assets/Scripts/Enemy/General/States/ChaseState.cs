using UnityEngine;

namespace SR_MXM
{
    public class ChaseState : IState
    {
        private readonly EnemyController _enemy;

        public ChaseState(EnemyController enemy)
        {
            _enemy = enemy;
        }

        public void OnEnter()
        {
            _enemy.SetAnimBool("IsWalking", true);
        }

        public void FixedUpdate()
        {
            // Siempre mirar hacia el jugador
            _enemy.FacePlayer();

            // Moverse más rápido
            _enemy.Move(_enemy.chaseSpeed);

            // LÓGICA DE SALTO
            // Si hay un agujero frente a nosotros, o un obstáculo bajito, intentamos saltar
            bool hayAgujero = (_enemy.IsGroundAhead() == false);
            bool hayObstaculo = (_enemy.IsObstacleAhead() == true);

            if ((hayAgujero || hayObstaculo) && _enemy.isGrounded == true)
            {
                _enemy.Jump();
            }
        }

        public void Update() { }
        public void OnExit()
        {

            _enemy.SetAnimBool("IsWalking", false);
        }
    }
}