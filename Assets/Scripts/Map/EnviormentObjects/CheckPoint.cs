using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class CheckPoint : MonoBehaviour, ICulleable
    {
        [SerializeField] private InputActionReference pickupInput;
        private bool culled;
        public void Use(InputAction.CallbackContext context)
        {
            PlayerMegaSingleton.Instance.PlayerStats.RecoverMaxHealth();
            GameManager._instance.SaveGameData();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                pickupInput.action.started += Use;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                pickupInput.action.started -= Use;
            }
        }
        public bool getCulled()
        {
            return culled;
        }
        public void setCulled(bool culled)
        {
            this.culled = culled;
        }
    }
}