using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class PlayerArmMovement : MonoBehaviour
    {


        private void Start()
        {

        }
        void Update()
        {
            aimArm();
        }

        public void aimArm()
        {
            if (GameManager._instance != null && !GameManager._instance.getIsPaused())
            {
                Vector2 aimPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);//Posicion del raton en coordenadas del mundo

                Vector2 armPosition = new Vector2(transform.position.x, transform.position.y);//Transform del brazo en coordenadas del mundo

                Vector2 direction = (aimPosition - armPosition).normalized;//Direccion desde el brazo hasta el raton

                //Calculo del angulo y rotacion del brazo
                //Atan2 no es muy optimo que digamos... pero en 2D no hay transform.LookAt, para optimizarlo a mano son calculos muy complejos,
                //y todas las referncias de codigo que he podido encontrar estan escritas en C, por lo que hemos decidido dejarlo asi, ya que queremos dejar
                //lo más claro posible al jugador donde está apuntando
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; //Angulo en grados
                transform.rotation = Quaternion.Euler(0f, 0f, angle); //Rotacion del brazo
            }
        }


    }
}
