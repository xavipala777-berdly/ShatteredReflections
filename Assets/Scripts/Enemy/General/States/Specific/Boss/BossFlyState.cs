using PrimeTween;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

using static UnityEngine.RuleTile.TilingRuleOutput;
using Random = UnityEngine.Random;
using Transform = UnityEngine.Transform;

namespace SR_MXM
{
    public class BossFlyState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;
        private Vector2 _targetPos;
        private float _speed = 4f;
        private float _changeTargetTimer;

        private Vector2 _currentVelocity; 
        private float _smoothTime = 1f;


        private float laserTimer;
        private float laserCooldown = 3f;

        private GameObject _portalPrefab;
        private GameObject _laserPrefab;

        private SoundData mirrorSFX;
        private SoundData smallBeamSFX;

        public BossFlyState(EnemyController enemy, GameObject portalPrefab, GameObject laserPrefab, SoundData _mirrorSFX, SoundData _smallBeamSFX)
        {
            _enemy = enemy;
            _rb = enemy.GetComponent<Rigidbody2D>();
            _portalPrefab = portalPrefab;
            _laserPrefab = laserPrefab;
            mirrorSFX = _mirrorSFX;
            smallBeamSFX = _smallBeamSFX;
            
        }

        public void OnEnter()
        {
            _rb.gravityScale = 0;
            laserTimer = 1f;
            _rb.linearVelocity = Vector2.zero;
            SetNewRandomTarget();

        }

        public void Update()
        {
            laserTimer -= Time.deltaTime;
            _changeTargetTimer -= Time.deltaTime;
       

           
            if (Vector2.Distance(_enemy.transform.position, _targetPos) < 1f || _changeTargetTimer <= 0)
            {
                SetNewRandomTarget();
            }

            if (_enemy.IsPerformingAttack())
                return;

       
            if (_enemy.getCanUseAbilityCached() &&
                _enemy.GetCurrentAttack() == BossAttackType.Slam)
            {
                return;
            }

         
            if (laserTimer <= 0f)
            {
                _enemy.StartCoroutine(LaserWhileFlying());
                laserTimer = laserCooldown;
            }

        }

        public void FixedUpdate()
        {
           
            _rb.position = Vector2.SmoothDamp(
                _rb.position,
                _targetPos,
                ref _currentVelocity,
                _smoothTime,
                _speed,
                Time.fixedDeltaTime
            );
        }

        private IEnumerator LaserWhileFlying()
        {
            _enemy.SetPerformingAttack(true);
    
            Transform player = _enemy.GetPlayerTransform();

            if (player == null)
            {
                _enemy.SetPerformingAttack(false);
                yield break;
            }

        
            float minX = _enemy.GetMinX();
            float maxX = _enemy.GetMaxX();
            float minY = _enemy.GetMinY();
            float maxY = _enemy.GetMaxY();

            Vector2 pos1 = GetRandomPointOnRectEdge(minX, maxX, minY, maxY);
            Vector2 pos2 = Vector2.zero;

            float playerX = player.position.x;
            float playerY = player.position.y;

            if (Random.value > 0.5f) 
            {
                pos2.x = (pos1.x < (minX + maxX) / 2f) ? maxX : minX;
                pos2.y = playerY;
            }
            else
            {
                pos2.y = (pos1.y < (minY + maxY) / 2f) ? maxY : minY;
                pos2.x = playerX;
            }

            GameObject p1 = Object.Instantiate(_portalPrefab, pos1, Quaternion.identity);
            GameObject p2 = Object.Instantiate(_portalPrefab, pos2, Quaternion.identity);
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(mirrorSFX).WithRandomPitch().Play();
            Vector2 dir = (pos2 - pos1).normalized;
            p1.transform.right = dir;
            p2.transform.right = -dir;

            Tween.ScaleY(p1.transform, 1, 0.6f);
            Tween.ScaleY(p2.transform, 1, 0.6f);

            yield return new WaitForSeconds(0.6f);

          
            GameObject laser = Object.Instantiate(_laserPrefab, pos1, Quaternion.identity);
            laser.transform.right = dir;

            float distance = Vector2.Distance(pos1, pos2);
            SpriteRenderer sr = laser.GetComponentInChildren<SpriteRenderer>();
            float spriteWidth = sr.sprite.bounds.size.x;
            float targetScaleX = distance / spriteWidth;

        
            laser.transform.localScale = new Vector3(0, 1, 1);
           Tween.ScaleX(laser.transform, targetScaleX, 0.2f);
          
            yield return new WaitForSeconds(1.15f);
            
            Tween.ShakeLocalPosition(laser.transform, strength: new Vector3(0, 0.1f), duration: 2.5f, frequency: 30);
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(smallBeamSFX).WithRandomPitch().Play();
            yield return new WaitForSeconds(1f); 
            Tween.ScaleY(laser.transform, 0, 1f);
            
            yield return new WaitForSeconds(1f);
            Tween.ScaleY(p1.transform, 0.01f, 0.6f);
            Tween.ScaleY(p2.transform, 0.01f, 0.6f);
            yield return new WaitForSeconds(0.6f);

            Object.Destroy(p1);
            Object.Destroy(p2);
            Object.Destroy(laser);


            _enemy.ConsumeAbility();
            _enemy.ResetHabilityTimer();
            _enemy.SetPerformingAttack(false);
        }

        private Vector2 GetRandomPointOnRectEdge(float minX, float maxX, float minY, float maxY)
        {
            int edge = Random.Range(0, 4);

            switch (edge)
            {
                case 0: // IZQUIERDA
                    return new Vector2(minX, Random.Range(minY, maxY));

                case 1: // DERECHA
                    return new Vector2(maxX, Random.Range(minY, maxY));

                case 2: // ARRIBA
                    return new Vector2(Random.Range(minX, maxX), maxY);

                case 3: // ABAJO
                default:
                    return new Vector2(Random.Range(minX, maxX), minY);
            }
        }

        private void SetNewRandomTarget()
        {
            _targetPos = new Vector2(
                Random.Range(_enemy.GetMinX(), _enemy.GetMaxX()),
                Random.Range(_enemy.GetMinY(), _enemy.GetMaxY())
            );

           
            if (Vector2.Distance(_rb.position, _targetPos) < 4f)
            {
                SetNewRandomTarget();
                return;
            }

            _changeTargetTimer = Random.Range(2f, 4f);
        }

        public void OnExit() { }
    }
}