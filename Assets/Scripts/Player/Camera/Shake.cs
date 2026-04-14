using Unity.Cinemachine;
using UnityEngine;

namespace SR_MXM
{
    public class Shake : MonoBehaviour
    {
        [SerializeField] CinemachineImpulseSource screenShake;
        [SerializeField] float powerAmount;

        public void ScreenShake(Vector3 dir)
        {
            screenShake.GenerateImpulseWithVelocity(dir * powerAmount);
        }
    }
}
