using SR_MXM;
using UnityEngine;

public class EnemyAttackHit : MonoBehaviour
{
    [SerializeField] int attackDMG;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
        {
            player.RecieveDMG(attackDMG);
            Debug.Log("COLLEJA");
            
        }
    }
}
