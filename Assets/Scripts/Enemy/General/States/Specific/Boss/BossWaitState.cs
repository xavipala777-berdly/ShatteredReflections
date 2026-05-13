using UnityEngine;

using UnityEngine;

namespace SR_MXM
{
    public class BossWaitState : IState
    {
        private float _duration;
        private float _timer;
        private bool _isFinished;

        public BossWaitState(float duration)
        {
            _duration = duration;
        }

        public void OnEnter()
        {
            _timer = _duration;
            _isFinished = false;
        }

        public void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0) _isFinished = true;
        }

        public bool IsFinished() => _isFinished;
        public void FixedUpdate() { }
        public void OnExit() { }
    }
}