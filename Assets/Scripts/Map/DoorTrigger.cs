using System;
using UnityEngine;

namespace SR_MXM
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DoorTrigger : MonoBehaviour
    {
        public event Action OnPlayerEnterInRoom;
        private BoxCollider2D closeTrigger;
        private void Awake()
        {
            closeTrigger = GetComponent<BoxCollider2D>();
            closeTrigger.isTrigger = true;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.parent.TryGetComponent<PlayerMovement>(out PlayerMovement p))
            {
                OnPlayerEnterInRoom?.Invoke();
            }
        }
    }
}