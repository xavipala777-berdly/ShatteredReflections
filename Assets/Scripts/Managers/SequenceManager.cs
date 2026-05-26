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
            PlayerStats.OnPLayerDead += DetenerMusicaPorMuerte;
            _eventArribarBoss.OnEvent += DetenerMusicaPorMuerte;
        }

        private void OnDisable()
        {
            PlayerStats.OnPLayerDead -= DetenerMusicaPorMuerte;
            _eventArribarBoss.OnEvent -= DetenerMusicaPorMuerte;
        }



        private void DetenerMusicaPorMuerte()
        {
         
            SoundManager.instance.StopSound(InGameMusic);
            isMusicPlaying = false;
        }
        public void StartSequence()
        {
            StartCoroutine(GenerateMapSequence());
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