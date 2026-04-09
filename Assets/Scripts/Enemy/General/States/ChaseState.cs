using UnityEngine;

public class ChaseState : IState
{
    private readonly EnemyController _enemy;

    public ChaseState(EnemyController enemy)
    {
        _enemy = enemy;
    }

    public void OnEnter()
    {
        // Podrías activar animación de correr enfadado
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
    public void OnExit() { }
}