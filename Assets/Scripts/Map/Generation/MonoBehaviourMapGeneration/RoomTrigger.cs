using System;
using UnityEngine;

namespace SR_MXM
{
    public class RoomTrigger : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D roomTrigger;

        public event Action OnPlayerEnter;
        public event Action OnPlayerExit;
        public event Action<MonoBehaviour> OnGameObjectEnter;
        public event Action<MonoBehaviour> OnGameObjectExit;

        void Awake()
        {
            roomTrigger = GetComponent<BoxCollider2D>();
            roomTrigger.isTrigger = true;
        }
        public void setTriggerSize(int width, int height)
        {
            roomTrigger.offset = new Vector2Int(width * 10 / 2, -height * 10 / 2);
            roomTrigger.size = new Vector2Int(width, height) * 10;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                OnPlayerEnter?.Invoke();
                return;
            }
            GameObject go = collision.gameObject;
            if (collision.TryGetComponent(out EnemyPushbox ep))
            {
                go = ep.parent.gameObject;
            }
            if (go != null)
            {
                OnGameObjectEnter?.Invoke(go.GetComponent<MonoBehaviour>());
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision == null) return;

            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                OnPlayerExit?.Invoke();
                return;
            }
            GameObject go = collision.gameObject;
            
                if (collision.TryGetComponent(out EnemyPushbox ep))
                {
                    go = ep.parent.gameObject;
                }
            
          
            if (go != null)
            {
                //if (go.GetComponent<MonoBehaviour>() == null) Debug.Log("Ojo Cuidao Trigger"+go.name);
                OnGameObjectExit?.Invoke(go.GetComponent<MonoBehaviour>());
            }
        }
    }
}
