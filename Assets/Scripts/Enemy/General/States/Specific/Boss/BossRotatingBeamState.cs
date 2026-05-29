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
        private SoundData tpSFX;
        private SoundData _rotatingBeamSFX;
        private bool _isLaserActive = false;

       
        private Coroutine _launchCoroutine;

        public BossRotatingBeamState(EnemyController enemy, GameObject laserPrefab, SpriteRenderer sr, SoundData _tpSFX, SoundData rotatingBeamSFX)
        {
            _enemy = enemy;
            _laserPrefab = laserPrefab;
            _spriteRenderer = sr;
            tpSFX = _tpSFX;
            _rotatingBeamSFX = rotatingBeamSFX;
        }

        public void OnEnter()
        {
            _isFinished = false;
            _isLaserActive = false;
            _timer = 8f;

       
            _launchCoroutine = _enemy.StartCoroutine(LaunchSequence());
        }

        private IEnumerator LaunchSequence()
        {
            Rigidbody2D rb = _enemy.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;

            yield return Tween.Scale(_enemy.transform, endValue: 0f, duration: 0.2f, ease: Ease.InBack).ToYieldInstruction();

            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(tpSFX).WithRandomPitch().Play();
            _enemy.transform.position = _enemy.bossAreaCenter;

            Vector3 normalScale = new Vector3(_enemy.getFacing(), 1, 1);
            yield return Tween.Scale(_enemy.transform, endValue: normalScale, duration: 0.2f, ease: Ease.OutBack).ToYieldInstruction();
            _enemy.transform.position = _enemy.bossAreaCenter;
            Tween.Color(_spriteRenderer, Color.magenta, 1f);
            Tween.ShakeLocalPosition(_enemy.transform, strength: new Vector3(0.1f, 0.1f, 0), duration: 1f);
            yield return new WaitForSeconds(1f);
            _enemy.transform.position = _enemy.bossAreaCenter;
            Tween.Color(_spriteRenderer, Color.magenta, 1f);
            Tween.ShakeLocalPosition(_enemy.transform, strength: new Vector3(0.1f, 0.1f, 0), duration: 1f);
            yield return new WaitForSeconds(1f);
            _enemy.transform.position = _enemy.bossAreaCenter;
            _instance = Object.Instantiate(_laserPrefab, _enemy.transform.position, Quaternion.identity);
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_rotatingBeamSFX).WithRandomPitch().Play();

            float finalLength = Vector2.Distance(_enemy.bossAreaCenter, new Vector2(_enemy.GetMaxX(), _enemy.GetMaxY()));
            _instance.transform.localScale = new Vector3(0f, 1.5f, 1f);
            _enemy.transform.position = _enemy.bossAreaCenter;
            Tween.ScaleX(_instance.transform, endValue: finalLength, duration: 0.5f, ease: Ease.OutExpo);
            _isLaserActive = true;
        }

        public void Update()
        {
            if (_isLaserActive && _instance != null)
            {
                _instance.transform.position = _enemy.transform.position;
                _instance.transform.Rotate(0, 0, 120f * Time.deltaTime);

                _timer -= Time.deltaTime;
                if (_timer <= 0)
                {
                    Object.Destroy(_instance);
                    _enemy.ConsumeAbility();
                    _enemy.ResetHabilityTimer();
                    _isFinished = true;
                }
            }
        }

        public void OnExit()
        {
       
            if (_launchCoroutine != null)
            {
                _enemy.StopCoroutine(_launchCoroutine);
                _launchCoroutine = null;
            }

           
            Tween.StopAll(onTarget: _enemy.transform);

      
            Vector3 safeScale = new Vector3(_enemy.getFacing(), 1f, 1f);
            _enemy.transform.localScale = safeScale;

     
            Tween.Color(_spriteRenderer, Color.white, 0.2f);

            if (_instance != null)
            {
                GameObject laserToDestroy = _instance;
                Tween.ScaleX(laserToDestroy.transform, 0f, 0.2f).OnComplete(() => Object.Destroy(laserToDestroy));
            }
        }

        public bool IsFinished() => _isFinished;
        public void FixedUpdate() { }
    }
}