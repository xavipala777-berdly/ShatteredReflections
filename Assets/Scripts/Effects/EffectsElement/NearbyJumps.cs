using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;
using static UnityEngine.EventSystems.EventTrigger;

namespace SR_MXM
{
    [Serializable]
    public class NearbyJumping : ElementEffect
    {

        [Header("Stun duration (seconds)")]
        [SerializeField] private float stunnedTime;

        [Header("Range")]
        [SerializeField] private float rangeRadious;

        public override async Task Apply(Element_SO element, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            if(b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                if (e.IsChainActive) return;
                e.IsChainActive = true;
                EnemyController neighbor = e.GetClosestNeighbor(rangeRadious);
                if (neighbor != null && neighbor.IsChainActive)
                {
                    neighbor = null;
                }
                VisualEffect vCone = VFXManager.Instance.GetVfx();

                vCone.visualEffectAsset = element.Vfx;
                vCone.transform.SetParent(e.transform);
                vCone.transform.position = e.transform.position;

                if (neighbor != null)
                {

                    Vector3 direction = (neighbor.transform.position - e.transform.position).normalized;

                    // Como ya está mencionado en la parte de codigo de girar el brazo, Atan2 no es muy eficiente y son calculos matematicos bastante complejos, tampoco hemos encontrado codigos que podamos usar para optimizarlo asi que lo hemos decidido dejar asi....
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                    vCone.SetFloat("ConeAngleZ", angle);

                    element.ApplyEffects(neighbor);
                }
                else
                {
                    vCone.SetFloat("ConeAngleY", 0);

                }

                if (neighbor != null) vCone.Play();

                await Awaitable.WaitForSecondsAsync(stunnedTime);
                vCone.SetFloat("ConeAngleY", 90);
                vCone.SetFloat("ConeAngleZ", 0);

                vCone.Stop();
                vCone.transform.SetParent(null);

                VFXManager.Instance.ReturnVFX(vCone);
                e.IsChainActive = false;

            }



        }
    }
}
