using Unity.Cinemachine;
using UnityEngine;

namespace SR_MXM
{
    public class Boss2ndCamera : MonoBehaviour
    {

        [SerializeField] private MissatgeGlobal _eventArribarFase2;
        private CinemachineCamera fixedCamera;

        private void Awake()
        {
            fixedCamera = GetComponent<CinemachineCamera>();
        }
        private void OnEnable()
        {
            _eventArribarFase2.OnEvent += increasePriority;
            
        }

        private void OnDisable()
        {
            _eventArribarFase2.OnEvent -= increasePriority;
        }

        private void increasePriority()
        {
            fixedCamera.Priority = 20;
        }


    }

}
