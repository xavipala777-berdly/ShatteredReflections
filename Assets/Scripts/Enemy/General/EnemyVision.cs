using SR_MXM;
using UnityEngine;

namespace SR_MXM
{
    public class EnemyVision : MonoBehaviour
    {
        private EnemyController enemy;

        private void Awake()
        {

            enemy = GetComponentInParent<EnemyController>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {

            if (other.TryGetComponent<PlayerMovement>(out var player))
            {
                float playerX = player.transform.position.x;
                float enemyX = enemy.transform.position.x;

                bool estaDelante =
                    (enemy.getFacing() == 1 && playerX > enemyX) ||
                    (enemy.getFacing() == -1 && playerX < enemyX);

                if (estaDelante)
                {
                    enemy.SetPlayer(player.transform);
                }
            }



        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerMovement>(out var player))
            {
                enemy.ClearPlayer();
            }
        }

    }
}
