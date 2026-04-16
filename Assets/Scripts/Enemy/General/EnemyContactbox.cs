using SR_MXM;
using UnityEngine;

namespace SR_MXM{
    public class EnemyContactScript : MonoBehaviour
    {
        //ESTE SCRIPT ES EL ENCARGADO DE LA HITBOX POR CONTACTO DE TODOS LOS ENEMIGOS (no requiere animacion ni timing)

        [SerializeField]
        private int knockback;
        private void OnTriggerEnter2D(Collider2D other)
        {
           

            if (other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
            {
                player.RecieveDMG(5, knockback, this.transform);
                Debug.Log("TOMA MANGO");
            }

            
        }
    }

}
