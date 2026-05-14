using UnityEngine;

namespace SR_MXM
{
    public class BossChangeBackgroundState : IState
    {
        private float _duration;
        private float _timer;
        private MissatgeGlobal _eventCanviarFons;

        public BossChangeBackgroundState(float duration, MissatgeGlobal onBackgroundChange)
        {
            _duration = duration;
            _eventCanviarFons = onBackgroundChange;
        }

        public void OnEnter()
        {
            _timer = 0;
            
            Debug.Log("SALTIMBANQUI - Iniciando cambio de fondo");
        }

      
        public void Update()
        {
            _timer += Time.deltaTime;
          
        }

        public void FixedUpdate() { }

        public bool IsFinished() => _timer >= _duration;

        public void OnExit()
        {
            _eventCanviarFons?.Raise();
            Debug.Log("SALTIMBANQUI - Fin del estado");
        }
    }
}