using SR_MXM;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SR_MXM {
    public class KillMapTrigger : MonoBehaviour
    {
        private Collider2D hitbox;
        private PlayerStats playerStats;
        private bool playerInside;
        private Coroutine damageCoroutine;

        private void Awake()
        {
            hitbox = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.TryGetComponent<PlayerStats>(out PlayerStats p))
            {
                playerInside = true;
                if (playerStats == null) playerStats = p;
                if (damageCoroutine == null) damageCoroutine = StartCoroutine(makeDamage());
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.TryGetComponent<PlayerStats>(out PlayerStats p))
            {
                playerInside = false;
            }
        }
        private IEnumerator makeDamage()
        {
            while (playerInside)
            {
                
                playerStats.RecieveDMG(1, 0, transform);
                yield return new WaitForSeconds(0.1f);
            }
            damageCoroutine = null;
        }
    }
}
