using UnityEngine;

namespace SR_MXM
{
    public class AttackState : IState
    {
        private readonly EnemyController _enemy;
        private float _attackDuration;
        private float _timer;

        public AttackState(EnemyController enemy, float duration)
        {
            _enemy = enemy;
            _attackDuration = duration;
        }

        public void OnEnter()
        {
            _timer = 0f;
            _enemy.StopMoving();
            _enemy.FacePlayer();


            _enemy.SetAnimTrigger("attack");
            Debug.Log("¡Ataque!");
        }

        public void Update()
        {
            _timer = _timer + Time.deltaTime;
        }

        public void OnExit()
        {
            // VOLVER AL COLOR NORMAL
            _enemy.GetComponent<SpriteRenderer>().color = Color.white;
        }

        // Condición que el FSM chequeará para salir de este estado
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
   