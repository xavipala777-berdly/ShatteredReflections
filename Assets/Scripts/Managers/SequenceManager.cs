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
            MapController.Instance.GenMap();
            yield return new WaitForNextFrameUnit();
            player.transform.position = GameManager._instance.LastCheckpointChecked.transform.position + Vector3.up;
            player.SetActive(true);
            yield return new WaitForEndOfFrameUnit();
        }

    }
}