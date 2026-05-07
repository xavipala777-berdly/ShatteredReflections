using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace SR_MXM
{
    public interface IPooledObject
    {
        void OnSpawned();
        void OnReturned();
        void SetPoolReference(IPoolable pool);
    }

    public interface IPoolable
    {
        void Return(MonoBehaviour obj);
    }

    [Serializable]
    public class Pool : IPoolable
    {
        private readonly Queue<GameObject> _available = new();
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly bool _expandable;

        public Pool(GameObject prefab, int initialSize, bool expandable = true, Transform parent = null)
        {
            Debug.Assert(prefab.GetComponent<IPooledObject>() is not null, $"Pool: ERROR GameObject is not IPooledObject");

            _prefab = prefab;
            _expandable = expandable;
            _parent = parent;

            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = CreateNew();
                _available.Enqueue(obj);
            }
        }

        private GameObject CreateNew()
        {
            GameObject obj = UnityEngine.Object.Instantiate(_prefab);
            if (_parent) obj.transform.SetParent(_parent, false);
            obj.gameObject.SetActive(false);
            obj.GetComponent<IPooledObject>().SetPoolReference(this);
            return obj;
        }

        public GameObject Get()
        {
            if (_available.Count == 0)
            {
                if (_expandable)
                {
                    _available.Enqueue(CreateNew());
                }
                else
                {
                    Debug.LogWarning($"Pool of {_prefab.name} is empty!");
                    return null;
                }
            }

            GameObject obj = _available.Dequeue();
            obj.GetComponent<IPooledObject>().OnSpawned();
            obj.gameObject.SetActive(true);
            return obj;
        }

        public void Return(MonoBehaviour obj)
        {
            obj.GetComponent<IPooledObject>().OnReturned();
            obj.gameObject.SetActive(false);
            _available.Enqueue(obj.gameObject);
        }
    }
}
