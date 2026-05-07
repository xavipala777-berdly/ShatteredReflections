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

        public BossSlamAttackState(EnemyController enemy)
        {
            _enemy = enemy;
            _rb = enemy.GetComponent<Rigidbody2D>();
        }

        public void OnEnter()
        {
            _isFinished = false;

            _enemy.ConsumeAbility();
            _enemy.SetPerformingAttack(true);

            _enemy.StartCoroutine(SlamSequence());
        }

        private IEnumerator SlamSequence()
        {
           
            Transform player = _enemy.GetPlayerTransform();
            if (player == null)
            {
                _isFinished = true;
                yield break;
            }
            
            float topY = _enemy.GetMaxY();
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


            float bottomY = _enemy.GetMinY();
            while (_enemy.transform.position.y > bottomY + 0.2f)
            {
                _rb.position += Vector2.down * 30f * Time.deltaTime;
                yield return null;
            }
          
            _enemy.SetAnimTrigger("Slam");
          //  Tween.ScaleY(_enemy.transform, 0.7f, 1f);
            Tween.ScaleY(_enemy.transform, endValue: 0.8f, duration: 0.4f, cycles: 4, cycleMode: CycleMode.Yoyo);
            yield return new WaitForSeconds(0.5f);
          //  Tween.ScaleY(_enemy.transform, 1f, 1f);
            

            float returnY = (topY + bottomY) / 1.5f; 
            Vector2 recoveryPos = new Vector2(_enemy.transform.position.x, returnY);

            while (Vector2.Distance(_enemy.transform.position, recoveryPos) > 0.2f)
            {
              
                _rb.position = Vector2.MoveTowards(_rb.position, recoveryPos, 5f * Time.deltaTime);
                yield return null;
            }



            _enemy.ResetHabilityTimer();
            _enemy.SetPerformingAttack(false);
          

            _rb.gravityScale = 0;
            _rb.linearVelocity = Vector2.zero;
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
        }
    }
}