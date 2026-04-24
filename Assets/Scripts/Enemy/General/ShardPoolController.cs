using UnityEngine;
using System.Collections; // Necesario para las Corrutinas

namespace SR_MXM
{
    public class ShardPoolController : MonoBehaviour, IPooledObject
    {
        private IPoolable _pool;

        private bool _isReturned = true;
        private Coroutine _autoReturnRoutine;

        [Header("Settings")]
        [SerializeField] private float _lifeTime = 10f; 

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }

    
        public void Init()
        {
            _isReturned = false;
            HandleAutoReturn();
        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
        }

        public void OnReturned()
        {
            gameObject.SetActive(false);
        }

        public void ReturnToPool()
        {
          
            if (_isReturned) return;

            _isReturned = true;

 
            if (_autoReturnRoutine != null)
            {
                StopCoroutine(_autoReturnRoutine);
                _autoReturnRoutine = null;
            }

            if (_pool != null)
            {
                _pool.Return(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public void HandleAutoReturn()
        {
            if (_isReturned) return;
            _autoReturnRoutine = StartCoroutine(AutoReturn());
        }

        private IEnumerator AutoReturn()
        {
            yield return new WaitForSeconds(_lifeTime);

            if (!_isReturned)
            {
                ReturnToPool();
            }
        }
    }
}