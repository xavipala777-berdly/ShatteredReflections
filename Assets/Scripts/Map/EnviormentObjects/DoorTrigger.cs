using System;
using UnityEngine;

namespace SR_MXM
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DoorTrigger : MonoBehaviour
    {
        public event Action OnPlayerEnterInRoom;
        public bool alreadyEnter = false;
        private BoxCollider2D closeTrigger;
        [SerializeField] private MissatgeGlobal _eventArribarBoss;
        private void Awake()
        {
            closeTrigger = GetComponent<BoxCollider2D>();
            closeTrigger.isTrigger = true;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!alreadyEnter && collision.transform.parent.TryGetComponent<PlayerMovement>(out PlayerMovement p))
            {
                alreadyEnter = true;
                OnPlayerEnterInRoom?.Invoke();
                _eventArribarBoss.Raise();
            }
        }
    }
}