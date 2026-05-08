using UnityEngine;

namespace SR_MXM
{
    [RequireComponent(typeof(Collider2D))]
    public class TpSpell : MonoBehaviour
    {
        [SerializeField] private Direction direction;
        [SerializeField] private Transform Target;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.parent.TryGetComponent<PlayerMovement>(out PlayerMovement p))
            {
                if (direction.IsVertical())
                {
                    p.transform.position = new Vector3(p.transform.position.x, Target.position.y, 0);
                }
                else
                {
                    p.transform.position = new Vector3(Target.position.x, p.transform.position.y, 0);
                }
            }

        }
    }
}
