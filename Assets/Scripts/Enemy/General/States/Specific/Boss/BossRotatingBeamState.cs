using PrimeTween;
using SR_MXM;
using Unity.VisualScripting;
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

        public BossRotatingBeamState(EnemyController enemy, GameObject laserPrefab, SpriteRenderer sr)
        {
            _enemy = enemy; _laserPrefab = laserPrefab;
            _spriteRenderer = sr;
        }

        public void OnEnter()
        {
            
            _isFinished = false;
            _timer = 6f; //durat
            _enemy.transform.position = _enemy.bossAreaCenter;
            Tween.Color(_spriteRenderer, Color.magenta, 2f);
            
            _instance = Object.Instantiate(_laserPrefab, _enemy.bossAreaCenter, Quaternion.identity);

            //largo para cubrir esquinas (espero que funcione)
            float length = Vector2.Distance(_enemy.bossAreaCenter, new Vector2(_enemy.GetMaxX(), _enemy.GetMaxY()));
            _instance.transform.localScale = new Vector3(length, 1.5f, 1f); 
        }

        public void Update()
        {
            if (_instance != null)
            {
                
                _instance.transform.position = _enemy.transform.position;
                _instance.transform.Rotate(0, 0, 40f * Time.deltaTime);
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0) _isFinished = true;
        }

        public bool IsFinished() => _isFinished;
        public void OnExit()
        {
            Tween.Color(_spriteRenderer, Color.white, 1f);
            Object.Destroy(_instance);
        }
        public void FixedUpdate() { }
    }

}
