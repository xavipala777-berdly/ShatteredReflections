using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class ProlonguedDamage : ElementEffect
    {
        [Header("How many damage does it get per hit")]
        [SerializeField] private int damageQuantity;

        [Header("How many hits does it keep recieveing damage")]
        [SerializeField] private float damagingHits;

        [Header("How many time (seconds) does it take between hits")]
        [SerializeField] private float damagingTime;


        public override async Task Apply(Element_SO _, IAttackable target)
        {

            if (target is not MonoBehaviour b) return;

            if (b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                e.ChangeColor(Color.red);
                for (int i = 0; i < damagingHits; i++)
                {
                    await Awaitable.WaitForSecondsAsync(damagingTime);
                    e.TakeDMG(damageQuantity);
                }
                e.ReturnToNormalSpeed();
            }

        }
    }
}
