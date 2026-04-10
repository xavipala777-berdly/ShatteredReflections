using SR_MXM;
using UnityEngine;

namespace SR_MXM{
    public class EnemyContactScript : MonoBehaviour
    {
        //ESTE SCRIPT ES EL ENCARGADO DE LA HITBOX POR CONTACTO DE TODOS LOS ENEMIGOS (no requiere animacion ni timing)

        private void OnTriggerEnter(Collider other)
        {
            /*
            if (other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats player))
            {
                //Marcos recuerda que el script para quitar vida sera /////////   "PlayerStats"
                player.RecieveDMG(dmg);
            }*/

            if (other.gameObject.TryGetComponent<PlayerMovement>(out PlayerMovement player))
            {
                Debug.Log("Ay");
            }

            
        }
    }

}
