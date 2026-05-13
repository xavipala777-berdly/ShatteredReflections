using PrimeTween;
using SR_MXM;
using System.Collections;
using UnityEngine;

namespace SR_MXM
{
    public class BossRotatingBeamState : IState
    {
        private EnemyController _enemy;
        private GameObject _laserPrefab;
        private GameObject _instance;
        private bool _isFinished;
        private float _timer;
        private SpriteRenderer _spriteRenderer;

        private bool _isLaserActive = false; // Control para que no rote antes de tiempo

        public BossRotatingBeamState(EnemyController enemy, GameObject laserPrefab, SpriteRenderer sr)
        {
            _enemy = enemy;
            _laserPrefab = laserPrefab;
            _spriteRenderer = sr;
        }

        public void OnEnter()
        {
            _isFinished = false;
            _isLaserActive = false;
            _timer = 8f; // Aumentamos el timer total (2s de carga + 6s de ataque)

            // Iniciamos la secuencia
            _enemy.StartCoroutine(LaunchSequence());
        }

        private IEnumerator LaunchSequence()
        {
        
            _enemy.transform.position = _enemy.bossAreaCenter;

       
            Tween.Color(_spriteRenderer, Color.magenta, 1f);

       
            Tween.ShakeLocalPosition(_enemy.transform, strength: new Vector3(0.1f, 0.1f, 0), duration: 1f);

            yield return new WaitForSeconds(1f);

         
            _instance = Object.Instantiate(_laserPrefab, _enemy.transform.position, Quaternion.identity);

           
            float finalLength = Vector2.Distance(_enemy.bossAreaCenter, new Vector2(_enemy.GetMaxX(), _enemy.GetMaxY()));

           
            _instance.transform.localScale = new Vector3(0f, 1.5f, 1f);

           
            Tween.ScaleX(_instance.transform, endValue: finalLength, duration: 0.5f, ease: Ease.OutExpo);

            _isLaserActive = true;
        }

        public void Update()
        {
            if (_isLaserActive && _instance != null)
            {
                // Solo rotamos y seguimos al boss cuando el láser ya ha sido "lanzado"
                _instance.transform.position = _enemy.transform.position;
                _instance.transform.Rotate(0, 0, 40f * Time.deltaTime);

                _timer -= Time.deltaTime; // Restar tiempo
                if (_timer <= 0)
                {
                    Object.Destroy(_instance);
                    _enemy.ConsumeAbility(); // <--- AÑADE ESTO
                    _enemy.ResetHabilityTimer();
                    _isFinished = true;
                }
            }

            
        }

        public void OnExit()
        {
            // Limpieza al salir
            Tween.Color(_spriteRenderer, Color.white, 1f);
            if (_instance != null)
            {
                // Efecto de desaparecer encogiéndose antes de destruir
                GameObject laserToDestroy = _instance;
                Tween.ScaleX(laserToDestroy.transform, 0f, 0.2f).OnComplete(() => Object.Destroy(laserToDestroy));
            }
        }

        public bool IsFinished() => _isFinished;
        public void FixedUpdate() { }
    }
}