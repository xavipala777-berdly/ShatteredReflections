using PrimeTween;
using System.Collections;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;
using Transform = UnityEngine.Transform;


namespace SR_MXM
{
    public class BossSlamAttackState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;


        private bool _isFinished;
        private Coroutine _attackCoroutine;

        private SoundData _stompSFX;
        public BossSlamAttackState(EnemyController enemy, SoundData stompSFX)
        {
            _enemy = enemy;
            _rb = enemy.GetComponent<Rigidbody2D>();
            _stompSFX = stompSFX;
        }

        public void OnEnter()
        {
            _isFinished = false;

            _enemy.ConsumeAbility();
            _enemy.SetPerformingAttack(true);

            _attackCoroutine = _enemy.StartCoroutine(SlamSequence());
        }

        private IEnumerator SlamSequence()
        {
            Transform player = _enemy.GetPlayerTransform();
            if (player == null) { _isFinished = true; yield break; }

       
            float topY = _enemy.GetMaxY();
            float bottomY = _enemy.GetMinY(); 
            Vector2 targetTop = new Vector2(_enemy.transform.position.x, topY);

        
            while (Vector2.Distance(_enemy.transform.position, targetTop) > 0.2f)
            {
                _rb.position = Vector2.MoveTowards(_rb.position, targetTop, 8f * Time.deltaTime);
                yield return null;
            }

     
            float trackTime = Random.Range(1f, 2.5f);
            float timer = 0f;
            while (timer < trackTime)
            {
                if (player != null)
                {
                    Vector2 trackPos = new Vector2(player.position.x, topY);
                    _rb.position = Vector2.Lerp(_rb.position, trackPos, 5f * Time.deltaTime);
                }
                timer += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(0.3f);

         
            float failSafeTimer = 2f;
            _rb.gravityScale = 0;

         
            while (_enemy.transform.position.y > bottomY && failSafeTimer > 0)
            {
                _rb.linearVelocity = Vector2.down * 35f;
                failSafeTimer -= Time.deltaTime;
                yield return null;
            }

            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(_stompSFX).WithRandomPitch().Play();
            _rb.linearVelocity = Vector2.zero;
            _rb.position = new Vector2(_rb.position.x, bottomY);

      
            _enemy.SetAnimTrigger("Slam");

       
            Tween.ScaleY(_enemy.transform, endValue: 0.8f, duration: 0.2f, cycles: 2, cycleMode: CycleMode.Yoyo);

            yield return new WaitForSeconds(0.6f);

         
            float returnY = _enemy.transform.position.y + 2f;
            Vector2 recoveryPos = new Vector2(_enemy.transform.position.x, returnY);

            while (Vector2.Distance(_rb.position, targetTop) > 0.2f)
            {
                _rb.position = Vector2.MoveTowards(_rb.position, targetTop, 8f * Time.fixedDeltaTime);
                yield return new WaitForFixedUpdate();
            }


            _rb.linearVelocity = Vector2.zero;
            _enemy.ResetHabilityTimer();
            _enemy.SetPerformingAttack(false);
            _isFinished = true;
        }

        public bool IsFinished()
        {

            return _isFinished;
        }

        public void Update() { }
        public void FixedUpdate() { }
        public void OnExit() {

            _enemy.SetPerformingAttack(false);
          
            _enemy.ResetHabilityTimer();

            if (_attackCoroutine != null)
            {
                _enemy.StopCoroutine(_attackCoroutine);
                _attackCoroutine = null;
            }
        }
    }
}