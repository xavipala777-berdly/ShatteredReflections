using UnityEngine;

namespace SR_MXM
{
    public class BossChangeBackgroundState : IState 
    {
        private float _duration;
        private float _timer;
        private System.Action _onBackgroundChange;

        public BossChangeBackgroundState(float duration, System.Action onBackgroundChange)
        {
            _duration = duration;
            _onBackgroundChange = onBackgroundChange;
        }

        public void OnEnter()
        {
            _timer = 0;
            _onBackgroundChange?.Invoke();
            Debug.Log("SALTIMBANQUI");
                                         
        }

        public void OnUpdate() => _timer += Time.deltaTime;
        public bool IsFinished() => _timer >= _duration;
        public void OnExit() { }
    }
}
