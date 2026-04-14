using SR_MXM;
using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class evilProjectile : MonoBehaviour, IPooledObject
    {
        private IPoolable _pool;

        [SerializeField]
        private int _dmg = 5;
        [SerializeField]
        private float _speed = 3;
        private Rigidbody2D _body;
        private bool _isReturned = true;
        private Coroutine _autoReturnRoutine;
        private void Awake()
        {
           
            _body = GetComponent<Rigidbody2D>();
            
        }
       
        public void Init()
        {
            _isReturned = false;
            HandleAutoReturn();
        }

        public void OnReturned()
        {
            gameObject.SetActive(false);
        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
        }

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
            {
                player.RecieveDMG(_dmg);
                Debug.Log("PORQUEEEE");
            }
            else
            {
                Debug.Log("PORQUE TE TATUATIS");
            }

                _isReturned = true;
            if (_autoReturnRoutine != null)
            {
                StopCoroutine(_autoReturnRoutine);
                _autoReturnRoutine = null;
            }
            _pool.Return(this);
        }

      

        public void Shoot(Vector2 enemyPosOrigin, Vector2 playerPos)
        {
            

            Vector2 direction = (playerPos - enemyPosOrigin).normalized;

            transform.position = enemyPosOrigin;
            _body.linearVelocity = direction * _speed;//disparamos en la direccion del raton
            _body.transform.right = direction;

        }

        public IEnumerator AutoReturn()
        {
            yield return new WaitForSeconds(7);
            if (!_isReturned)
            {
                _pool.Return(this);
            }
        }

        public void HandleAutoReturn()
        {

            if (_isReturned) return;

            _autoReturnRoutine = StartCoroutine(AutoReturn());

        }
    }

}
