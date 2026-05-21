using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;

namespace SR_MXM
{
    [Serializable]
    public class Stun : ElementEffect
    {

        [Header("Stun duration (seconds)")]
        [SerializeField] private float stunnedTime;


        public override async Task Apply(Element_SO element, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            if(b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                e.ChangeSpeed(0);
                VisualEffect v = VFXManager.Instance.GetVfx();
                v.visualEffectAsset = element.Vfx;
                v.transform.SetParent(e.transform);
                v.transform.localPosition = Vector3.zero;
                v.Play();
                await Awaitable.WaitForSecondsAsync(stunnedTime);
                v.Stop();

                VFXManager.Instance.ReturnVFX(v);

                e.ReturnToNormalSpeed();
            }



        }
    }
}
