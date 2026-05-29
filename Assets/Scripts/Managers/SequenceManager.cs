using NUnit.Framework.Interfaces;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM {
    public class SequenceManager : MonoBehaviour
    {
        public static SequenceManager Instance;
        [SerializeField] private GameObject player;
        [SerializeField] private SoundData InGameMusic;
        [SerializeField] private MissatgeGlobal _eventArribarBoss;
        [SerializeField] private MissatgeGlobal _returnMenu;
        private bool isMusicPlaying;
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else Destroy(this);
        }

        private void OnEnable()
        {
            PlayerStats.OnPLayerDead += DetenerMusica;
            _eventArribarBoss.OnEvent += DetenerMusica;
            _returnMenu.OnEvent += DetenerMusica;
        }

        private void OnDisable()
        {
            PlayerStats.OnPLayerDead -= DetenerMusica;
            _eventArribarBoss.OnEvent -= DetenerMusica;
            _returnMenu.OnEvent -= DetenerMusica;
        }



        private void DetenerMusica()
        {
         
            SoundManager.instance.StopSound(InGameMusic);
            Debug.Log("MUSICA PARADA");
            isMusicPlaying = false;
        }
        public void StartSequence()
        {
            StartCoroutine(GenerateMapSequence());
            GameManager._instance.setInGame(true);
            GameManager._instance.setIsPaused(false);
            RefillInventory();
        }

        private void RefillInventory()
        {
            ItemData itemData = null;
            foreach (ItemSave item in GameManager._instance.gameData.run.equiped)
            {

                itemData = ItemGenerator.Instance._avaiableItems[item.index];

                InventoryController.Instance.AddItem(itemData, null, item.amount);
                if (item.amount > 1)
                {
                    InventoryController.Instance.AddItem(itemData, null, item.amount - 1);
                }

                Slot slotItem = null; //Tenemos que encontrar el slot porque el equip lo pide, tristeza

                foreach (Slot s in InventoryController.Instance.slots)
                {
                    if (s.isUsed && s.itemData == itemData)
                    {
                        slotItem = s;
                        break;
                    }
                }

                if (slotItem != null)
                {
                    InventoryController.Instance.Equip(itemData, slotItem);
                }

            }
            foreach (ItemSave item in GameManager._instance.gameData.run.inventory)
            {
                itemData = ItemGenerator.Instance._avaiableItems[item.index];
                if (ItemGenerator.Instance._avaiableItems[item.index].IsStackeable)
                {
                    InventoryController.Instance.AddItem(itemData, null, 1);
                    if (item.amount > 1)
                    {
                        InventoryController.Instance.AddItem(itemData, null, item.amount - 1);
                    }
                }
                else
                {
                    InventoryController.Instance.AddItem(itemData, null, 1);
                }

            }

        }

        private IEnumerator GenerateMapSequence()
        {
            if (GameManager._instance.playingFromSave) MapController.Instance.GenerateFromSave(GameManager._instance.gameData);
            else MapController.Instance.GenerateNewRandomSeed();

            yield return new WaitForNextFrameUnit();
            Debug.Log(MapController.Instance.spawnPosition+" pinpanposition");
            if (!isMusicPlaying)
            {
                SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(InGameMusic).Play();
                isMusicPlaying = true;
            }

            player.transform.position = MapController.Instance.spawnPosition;
            player.SetActive(true);
            yield return new WaitForEndOfFrameUnit();
        }

    }
}