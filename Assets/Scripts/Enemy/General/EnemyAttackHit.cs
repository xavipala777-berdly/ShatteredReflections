using SR_MXM;
using UnityEngine;

namespace SR_MXM
{
    public class EnemyAttackHit : MonoBehaviour
    {
        [SerializeField] int attackDMG;
        [SerializeField] int knockback;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
            {
                player.RecieveDMG(attackDMG, knockback, this.transform);


            }
        }
    }

}
