using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace SR_MXM
{
    public class PooledVFX : MonoBehaviour, IPooledObject
    {
        private VisualEffect _effect;
        private IPoolable _pool;
        private Coroutine _autoReturnRoutine;

        void Awake()
        {
            _effect = GetComponent<VisualEffect>();
        }

        public void PlayAtPosition(Vector3 pos, float lifeTime = 1f)
        {
            _effect.transform.position = pos;
            transform.SetParent(null);

            if (_autoReturnRoutine != null) StopCoroutine(_autoReturnRoutine);
            _autoReturnRoutine = StartCoroutine(AutoReturn(lifeTime));
        }

        public void PlayAttachedTo(Transform parent)
        {
            _effect.transform.SetParent(parent);
            transform.localPosition = Vector3.zero;
            if (_autoReturnRoutine != null)
            {
                StopCoroutine(_autoReturnRoutine);
                _autoReturnRoutine = null;
            }
        }

        public void OnReturned()
        {
            gameObject.SetActive(false);
            transform.SetParent(null);
        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
            _effect.Play();
        }

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }

        public void StopAndReturn()
        {
            _effect.Stop();
            if(gameObject.activeSelf)
            {
                if(_autoReturnRoutine != null)
                {
                    StopCoroutine(_autoReturnRoutine);
                    _autoReturnRoutine = null;
                }
                StartCoroutine(AutoReturn(1f));

            }
        }

        private IEnumerator AutoReturn(float delay)
        {
            yield return new WaitForSeconds(delay);
            _pool.Return(this);
        }
    }
}