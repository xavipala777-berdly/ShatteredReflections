using PrimeTween;
using UnityEngine;

namespace SR_MXM
{
    public class AbilityAttackState : IState
    {
        private readonly EnemyController _enemy;
        private float _timer;
        private bool _hasJumped;
        private float _prepTime = 2f;
        private Sequence _chargeSequence;
        private float _maxDuration = 2.0f;
        public AbilityAttackState(EnemyController enemy)
        {
            _enemy = enemy;
        }

        public void OnEnter()
        {
            _timer = 0f;
            _hasJumped = false;

            _enemy.StopMoving();
            _enemy.SetAnimBool("IsWalking", false);
            _enemy.FacePlayer();

       
            float currentFacingSign = Mathf.Sign(_enemy.transform.localScale.x);
            Vector3 baseScale = new Vector3(currentFacingSign, 1f, 1f);

       
            _chargeSequence = Sequence.Create()
                .Group(Tween.Scale(_enemy.transform,
                    startValue: baseScale,
                    endValue: new Vector3(baseScale.x * 1.2f, 0.7f, 1f),
                    duration: _prepTime,
                    ease: Ease.InQuad));
        }

        public void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _prepTime && !_hasJumped)
            {
               
                if (_chargeSequence.isAlive) _chargeSequence.Stop();

            
                _enemy.JumpTowardsPlayer();
                _hasJumped = true;

          
                float jumpFacingSign = Mathf.Sign(_enemy.transform.localScale.x); //el sign te da si es negativo o positivo peak
                Vector3 jumpBaseScale = new Vector3(jumpFacingSign, 1f, 1f);

              
                _chargeSequence = Sequence.Create()
                    .Group(Tween.Scale(_enemy.transform,
                        startValue: _enemy.transform.localScale, 
                        endValue: new Vector3(jumpBaseScale.x * 0.8f, 1.3f, 1f),
                        duration: 0.15f,
                        ease: Ease.OutQuad))
                    .Chain(Tween.Scale(_enemy.transform,
                        endValue: jumpBaseScale,
                        duration: 0.2f,
                        ease: Ease.InOutQuad));
            }
        }

        public void FixedUpdate() { }

        public void OnExit()
        {
            if (_chargeSequence.isAlive)
            {
                _chargeSequence.Stop();
            }

     
            float currentFacingSign = Mathf.Sign(_enemy.transform.localScale.x);
            _enemy.transform.localScale = new Vector3(currentFacingSign, 1f, 1f);

            _enemy.ResetGravity();
            _enemy.ResetHabilityTimer();
            _enemy.FacePlayer();
        }

        public bool IsFinished()
        {
            return (_hasJumped && (_timer > _prepTime + 0.2f) && _enemy.getGrounded()) || _timer >= _maxDuration;
        }
    }
}