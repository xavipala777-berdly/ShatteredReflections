using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM {
    public class SequenceManager : MonoBehaviour
    {
        public static SequenceManager Instance;
        [SerializeField] private GameObject player;
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else Destroy(this);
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
            player.transform.position = MapController.Instance.spawnPosition;
            player.SetActive(true);
            yield return new WaitForEndOfFrameUnit();
        }

    }
}