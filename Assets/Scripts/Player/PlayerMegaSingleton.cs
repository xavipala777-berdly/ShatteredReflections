using UnityEngine;

namespace SR_MXM
{
    public class PlayerMegaSingleton : MonoBehaviour
    {
        public static PlayerMegaSingleton Instance;

        public PlayerMovement playerMovement;
        public PlayerAttack playerAttack;
        public PlayerStats playerStats;
        public PlayerPickup playerPickup;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        private void Start()
        {
            playerMovement = this.GetComponent<PlayerMovement>();
            playerAttack = this.GetComponent<PlayerAttack>();
            playerStats = this.GetComponent<PlayerStats>();
            playerPickup = this.GetComponent<PlayerPickup>();
        }

    }
}
