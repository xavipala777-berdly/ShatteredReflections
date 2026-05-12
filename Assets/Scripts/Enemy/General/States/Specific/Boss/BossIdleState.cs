using PrimeTween;
using SR_MXM;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SR_MXM
{
    public class BossIdleState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;
        private GameObject _mirror;
        public Action OnEnterAction;


        public BossIdleState(EnemyController enemy, GameObject _mirrorPrefab) 
        { 
            _enemy = enemy; _rb = enemy.GetComponent<Rigidbody2D>(); 
            _mirror = _mirrorPrefab;
        }

        public void OnEnter()
        {
            if (!_enemy.IsOnSecondPhase())
            {
                Tween.StopAll(_enemy.transform);
                Tween.Scale(_enemy.transform, 0.01f, duration: 0.5f);
                _rb.linearVelocity = Vector2.zero;
                OnEnterAction?.Invoke();

            }
            else
            {
                Tween.StopAll(_enemy.transform);
                Vector3 destination = new Vector3(_enemy.GetMaxX(), _enemy.bossAreaCenter.y,0);
                GameObject mirror = Object.Instantiate(_mirror, new Vector2(_enemy.GetMaxX(), _enemy.bossAreaCenter.y), Quaternion.identity);
                Tween.ScaleY(mirror.transform, 5f, 1f);
                Tween.ScaleX(mirror.transform, 2f, 1f);
                var seq = Sequence.Create(Tween.Position(_enemy.transform, destination, 3f));
                seq.Chain(Tween.ScaleX(_enemy.transform, 0f, 0.7f, Ease.InBack).OnComplete(() => Sala2Position() ));

                
                Debug.Log("OOOOOOOOOOOOOOOOOOOO");
            }




              
        }

        private void Sala2Position()
        {

        }
        public void Update() { }
        public void FixedUpdate() { }
        public void OnExit()
        {
            Tween.StopAll(_enemy.transform);
            Tween.Scale(_enemy.transform, 1f, duration: 0.5f);
        }
    }


}
