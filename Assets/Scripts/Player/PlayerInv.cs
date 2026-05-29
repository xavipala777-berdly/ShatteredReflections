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
        [SerializeField] private InputActionReference openCloseCrafting;
        private PlayerStats playerStats;

        [Header("Sound")]
        [SerializeField] private SoundData _openInvSFX;
        [SerializeField] private SoundData _closeInvSFX;
        [SerializeField] private SoundData _openCraftSFX;
        [SerializeField] private SoundData _closeCraftSFX;
        [SerializeField] private SoundData _consumeItemSFX;
        void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            consume.action.started += Consume;
            openCloseInventory.action.started += OpenCloseInventory;
            openCloseCrafting.action.started += OpenCloseCrafting;
        }


        //Obrir i/o tancar panell de crafting
        private void OpenCloseCrafting(InputAction.CallbackContext context)
        {
            if (InventoryController.Instance != null)
            {
                //Si el panell de crafteig ja estaba obert i el menu de pausa no està obert, desactivem el panell de crafteig
                if (InventoryController.Instance.panelCraft.activeSelf)
                {

                    if (!MainMenuManager.pauseOpen)
                    {
                        SoundManager.instance.CreateSound().WithSoundData(_closeCraftSFX).Play();
                        InventoryController.Instance.panelCraft.SetActive(false);
                        MainMenuManager.craftingOpen = false;
                        PlayerAttack.LockShoot(false);
                        Cursor.visible = false;
                        Time.timeScale = 1f;
                    }
                    //Reanudamos tiempo
                }
                else
                {
                    //Si el panell no estaba activat, desactivem el inventari i activem el panell de crafteig
                    if (!MainMenuManager.pauseOpen)
                    {
                        SoundManager.instance.CreateSound().WithSoundData(_openCraftSFX).Play();
                        InventoryController.Instance.panelInventory.SetActive(false);
                        InventoryController.Instance.panelCraft.SetActive(true);
                        MainMenuManager.craftingOpen = true;
                        MainMenuManager.inventoryOpen = false;
                        PlayerAttack.LockShoot(true);
                        Cursor.visible = true;
                        Time.timeScale = 0f;//Paramos tiempo
                    }
                }
            }
        }

        //Obrir i/o tancar panell de inventari
        private void OpenCloseInventory(InputAction.CallbackContext context)
        {
            if (InventoryController.Instance != null)
            {
                //Si el panell de inventory ja estaba obert i el menu de pausa no està obert, desactivem el panell de inventory

                if (InventoryController.Instance.panelInventory.activeSelf)
                {
                    if (!MainMenuManager.pauseOpen)
                    {
                        SoundManager.instance.CreateSound().WithSoundData(_closeInvSFX).Play();
                        InventoryController.Instance.panelInventory.SetActive(false);
                        MainMenuManager.inventoryOpen = false;
                        PlayerAttack.LockShoot(false);
                        Cursor.visible = false;
                        Time.timeScale = 1f;//Reanudamos tiempo
                    }
                }
                else
                {
                    //Si el panell no estaba activat, desactivem el crafteig i activem el panell de inventari
                    if (!MainMenuManager.pauseOpen)
                    {
                        SoundManager.instance.CreateSound().WithSoundData(_openInvSFX).Play();
                        InventoryController.Instance.panelCraft.SetActive(false);
                        InventoryController.Instance.panelInventory.SetActive(true);
                        PlayerAttack.LockShoot(true);
                        MainMenuManager.inventoryOpen = true;
                        MainMenuManager.craftingOpen= false;
                        Cursor.visible = true;
                        Time.timeScale = 0f;//Paramos tiempo
                    }
                }
            }
        }

        //Consumir item equipat
        private void Consume(InputAction.CallbackContext context)
        {
            if (!MainMenuManager.pauseOpen)
            {
                List<float> statsProvided = InventoryController.Instance.HotbarItem();
                if (statsProvided.Count > 0)
                {
                    SoundManager.instance.CreateSound().WithSoundData(_consumeItemSFX).WithRandomPitch().Play();

                    playerStats.RecoverHealth((int)statsProvided[0]);
                    playerStats.RecoverMana((int)statsProvided[1]);
                }
            }

        }

        private void OnDestroy()
        {
            consume.action.started -= Consume;
            openCloseInventory.action.started -= OpenCloseInventory;
            openCloseCrafting.action.started -= OpenCloseCrafting;
        }
    }
}
