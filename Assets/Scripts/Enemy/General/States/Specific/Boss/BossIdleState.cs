using PrimeTween;
using SR_MXM;
using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Sequence = PrimeTween.Sequence;

namespace SR_MXM
{
    public class BossIdleState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;
        private GameObject _mirrorPrefab;
        public Action OnEnterAction;
        private Sequence seq;
        private bool isTransitioningToPhase2 = false;

        public BossIdleState(EnemyController enemy, GameObject mirrorPrefab)
        {
            _enemy = enemy;
            _rb = enemy.GetComponent<Rigidbody2D>();
            _mirrorPrefab = mirrorPrefab;
        }

        public void OnEnter()
        {
            // Detenemos secuencia anterior si existe
            if (seq.isAlive) seq.Stop();

            if (!_enemy.IsOnSecondPhase())
            {
                isTransitioningToPhase2 = false;
                _rb.linearVelocity = Vector2.zero;

                // Efecto de desaparecer (Fase 1)
                Tween.Scale(_enemy.transform, 0.01f, duration: 0.5f);
                OnEnterAction?.Invoke();
            }
            else
            {
                isTransitioningToPhase2 = true;
                _rb.linearVelocity = Vector2.zero;

                Vector3 destination = new Vector3(_enemy.bossAreaCenter.x, _enemy.bossAreaCenter.y, 0);

          
                GameObject mirrorInstance = Object.Instantiate(_mirrorPrefab, destination, Quaternion.identity);
                mirrorInstance.transform.localScale = Vector3.zero;

                seq = Sequence.Create()

                    .Chain(Tween.Scale(mirrorInstance.transform, endValue: 2f, duration: 0.8f, ease: Ease.OutBack))
   
                    .Group(Tween.Position(_enemy.transform, destination, 1.2f, Ease.InOutQuad))
                    .Group(Tween.Scale(_enemy.transform, 1.5f, 1.2f))
                   
                    .Chain(Tween.Delay(0.5f))
              
                    .Chain(Tween.Scale(mirrorInstance.transform, 0f, 0.5f, Ease.InBack))
                    .OnComplete(() => {
                        isTransitioningToPhase2 = false;
                        Object.Destroy(mirrorInstance);
                        Sala2Position();
                    });
            }
        }

        private void Sala2Position()
        {
            _enemy.bossAreaCenter = new Vector2(2, 3);
        }

        public void Update() { }
        public void FixedUpdate() { }

        public void OnExit()
        {
            if (seq.isAlive) seq.Stop();

            // Solo recuperamos la escala si no estamos a mitad del viaje al espejo
            if (!isTransitioningToPhase2)
            {
                Tween.Scale(_enemy.transform, 1f, duration: 0.5f);
            }
        }

        public bool IsTransitioning() => isTransitioningToPhase2;
    }
}