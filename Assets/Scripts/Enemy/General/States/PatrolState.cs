using UnityEngine;

public class PatrolState : IState
{
    private readonly EnemyController _enemy;

    public PatrolState(EnemyController enemy)
    {
        _enemy = enemy;
    }

    public void OnEnter()
    {
        // Aquí podrías activar animación de caminar
    }

    public void FixedUpdate()
    {
        // Si hay una pared enfrente o no hay suelo (agujero), damos la vuelta
        if (_enemy.IsObstacleAhead() == true || _enemy.IsGroundAhead() == false)
        {
            _enemy.Flip();
        }

        // Caminar a velocidad de patrulla
        _enemy.Move(_enemy.patrolSpeed);
    }

    public void Update() { }
    public void OnExit() { }
}