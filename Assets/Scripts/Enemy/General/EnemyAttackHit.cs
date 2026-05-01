using SR_MXM;
using UnityEngine;



namespace SR_MXM
{
    public class EnemyAttackHit : MonoBehaviour
    {
        [SerializeField] int attackDMG;
        [SerializeField] int knockback;

   
        private float _currentMultiplier = 1f;


        public void SetMultiplier(float multiplier)
        {
            _currentMultiplier = multiplier;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
            {
            
                int finalDamage = Mathf.RoundToInt(attackDMG * _currentMultiplier);
                int finalKnockback = Mathf.RoundToInt(knockback * _currentMultiplier);

                player.RecieveDMG(finalDamage, finalKnockback, this.transform);
            }
        }
    }
}