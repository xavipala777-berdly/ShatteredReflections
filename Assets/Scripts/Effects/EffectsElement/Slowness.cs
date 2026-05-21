using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;
using static UnityEditor.Rendering.FilterWindow;

namespace SR_MXM
{
    [Serializable]
    public class Slowness : ElementEffect
    {
        [Header("Speed reduction (Multiplier)")]
        [SerializeField] private float slowMultiplier;

        [Header("How many time (seconds) does it get slowed")]
        [SerializeField] private float slowedTime;


        public override async Task Apply(Element_SO element, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            if (b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                e.ChangeSpeed(slowMultiplier);
                VisualEffect v = VFXManager.Instance.GetVfx();
                v.visualEffectAsset = element.Vfx;

                v.transform.SetParent(e.transform);
                v.transform.localPosition = Vector3.zero;

                v.Play();
                await Awaitable.WaitForSecondsAsync(slowedTime);
                VFXManager.Instance.ReturnVFX(v);
                e.ReturnToNormalSpeed();
            }

        }
    }
}
