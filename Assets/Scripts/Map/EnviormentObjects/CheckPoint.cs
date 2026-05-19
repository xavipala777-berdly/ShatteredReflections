using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class CheckPoint : MonoBehaviour, ICulleable
    {
        public static int lastId = 0;
        public int id;

        [SerializeField] private InputActionReference pickupInput;
        private bool culled;
        public void Use(InputAction.CallbackContext context)
        {
            Debug.Log("PaltidaGualdada");
            PlayerMegaSingleton.Instance.PlayerStats.RecoverMaxHealth();
            GameManager._instance.SaveGameData(this);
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