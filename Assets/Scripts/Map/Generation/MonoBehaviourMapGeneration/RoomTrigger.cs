using System;
using UnityEngine;

namespace SR_MXM
{
    public class RoomTrigger : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D roomTrigger;

        public event Action OnPlayerEnter;
        public event Action OnPlayerExit;
        public event Action<GameObject> OnGameObjectEnter;
        public event Action<GameObject> OnGameObjectExit;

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
            if (collision.TryGetComponent(out EnemyPushbox ep))
                {
                    OnGameObjectEnter?.Invoke(ep.parent.gameObject);
                    return;
                }
            OnGameObjectEnter?.Invoke(collision.gameObject);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                OnPlayerExit?.Invoke();
                return;
            }
            if (collision.TryGetComponent(out EnemyPushbox ep))
            {
                if (!ep.gameObject.activeInHierarchy) return;
                OnGameObjectExit?.Invoke(ep.parent.gameObject);
                return;
            }
            if (!collision.gameObject.activeInHierarchy) return; 
                OnGameObjectExit?.Invoke(collision.gameObject);
        }
    }
}