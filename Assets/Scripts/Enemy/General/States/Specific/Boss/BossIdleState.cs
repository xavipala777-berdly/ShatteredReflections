using PrimeTween;
using SR_MXM;
using System;
using UnityEngine;

namespace SR_MXM
{
    public class BossIdleState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;
        public static event Action OnEnterAction;

        public BossIdleState(EnemyController enemy) { _enemy = enemy; _rb = enemy.GetComponent<Rigidbody2D>(); }

        public void OnEnter()
        {
            Tween.ScaleX(_enemy.transform, 0.01f, 1f);
            Tween.ScaleY(_enemy.transform, 0.01f, 1f);
            _rb.linearVelocity = Vector2.zero;
            

            OnEnterAction?.Invoke();
        }
        public void Update() { }
        public void FixedUpdate() { }
        public void OnExit()
        {
            Tween.ScaleX(_enemy.transform, 1, 1f);
            Tween.ScaleY(_enemy.transform, 1, 1f);
        }
    }


}
