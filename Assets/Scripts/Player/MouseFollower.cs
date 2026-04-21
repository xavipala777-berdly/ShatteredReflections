using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class MouseFollower : MonoBehaviour
    {

        [SerializeField] private Sprite _sprite;
        private SpriteRenderer _spriteRenderer;
        private Vector3 newPos;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _spriteRenderer.sprite = _sprite;
        }

        private void FixedUpdate()
        {
            newPos = Camera.main.ScreenToWorldPoint(UnityEngine.InputSystem.Mouse.current.position.value);
            newPos.z = 10f;
            transform.position = newPos;
        }

    }
}
