using UnityEngine;


namespace SR_MXM
{
    public class WarningState : IState
    {
        private readonly EnemyController _enemy;
        private float _waitTime;
        private float _timer;

        public WarningState(EnemyController enemy, float waitTime)
        {
            _enemy = enemy;
            _waitTime = waitTime;
        }

        public void OnEnter()
        {
            _enemy.StopMoving();
            _enemy.SetAnimBool("IsWalking", false); 

            _timer = _waitTime;
            _enemy.FacePlayer();
        }

        public void Update()
        {
            _timer -= Time.deltaTime;
        }

        public void FixedUpdate() { }

        public void OnExit() { }

        public bool IsFinished()
        {
            return _timer <= 0f;
        }
    }
}