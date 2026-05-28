using UnityEngine;

namespace SR_MXM
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class SolidDoor : MonoBehaviour
    {
        private Collider2D doorCollider;
        private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite spriteClosed;
        [SerializeField] private DoorTrigger doorTrigger;
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            doorCollider = GetComponent<Collider2D>();
            doorCollider.enabled = false;
        }
        private void Start()
        {
            if (doorTrigger != null)
            {
                doorTrigger.OnPlayerEnterInRoom += CloseDoor;
            }
        }
        public void CloseDoor()
        {
            doorCollider.enabled = true;
            spriteRenderer.sprite = spriteClosed;
        }


    }

}