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

        public BossRotatingBeamState(EnemyController enemy, GameObject laserPrefab)
        {
            _enemy = enemy; _laserPrefab = laserPrefab;
        }

        public void OnEnter()
        {
            _isFinished = false;
            _timer = 6f; //durat
            _enemy.transform.position = _enemy.bossAreaCenter;

            _instance = Object.Instantiate(_laserPrefab, _enemy.bossAreaCenter, Quaternion.identity);

            //largo para cubrir esquinas (espero que funcione)
            float length = Vector2.Distance(_enemy.bossAreaCenter, new Vector2(_enemy.GetMaxX(), _enemy.GetMaxY()));
            _instance.transform.localScale = new Vector3(length, 5f, 1f); // 5f gros
        }

        public void Update()
        {
            if (_instance != null)
            {
                _instance.transform.Rotate(0, 0, 90f * Time.deltaTime); //veloc rot
            }
            _timer -= Time.deltaTime;
            if (_timer <= 0) _isFinished = true;


        }

        public bool IsFinished() => _isFinished;
        public void OnExit() => Object.Destroy(_instance);
        public void FixedUpdate() { }
    }

}
