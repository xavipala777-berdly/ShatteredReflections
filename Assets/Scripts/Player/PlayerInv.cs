using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class PlayerInv : MonoBehaviour
    {
        [SerializeField] private InputActionReference consume;
        [SerializeField] private InputActionReference openCloseInventory;
        private PlayerStats playerStats;
        void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            consume.action.started += Consume;
            openCloseInventory.action.started += OpenCloseInventory;
        }

        private void OpenCloseInventory(InputAction.CallbackContext context)
        {
            if (InventoryController.Instance != null)
            {
                if (InventoryController.Instance.panelInventory.activeSelf)
                {
                    InventoryController.Instance.panelInventory.SetActive(false);
                    Time.timeScale = 1f;//Reanudamos tiempo
                }
                else
                {
                    InventoryController.Instance.panelInventory.SetActive(true);
                    Time.timeScale = 0f;//Paramos tiempo
                }
            }
        }

        private void Consume(InputAction.CallbackContext context)
        {
            Debug.Log("Consume");
            List<float> statsProvided = InventoryController.Instance.HotbarItem();
            if (statsProvided.Count > 0)
            {
                playerStats.RecoverHealth((int)statsProvided[0]);
                playerStats.RecoverMana((int)statsProvided[1]);
            }

        }


    }
}
