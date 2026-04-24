using UnityEngine;

namespace SR_MXM
{
    public class PlayerMegaSingleton : MonoBehaviour
    {
        public static PlayerMegaSingleton Instance;

        public PlayerMovement PlayerMovement;
        public PlayerAttack PlayerAttack;
        public PlayerStats PlayerStats;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

    }
}
