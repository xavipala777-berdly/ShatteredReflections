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

        [Header("How many time (seconds) does it keep recieveing damage")]
        [SerializeField] private float damagingTime;


        public override async Task Apply(IAttackable target)
        {
            

            
        }
    }
}
