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

        //Sigue al raton
        private void FixedUpdate()
        {
            newPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            newPos.z = 10f;
            transform.position = newPos;
        }

    }
}
