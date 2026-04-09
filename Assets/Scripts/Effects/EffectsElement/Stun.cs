using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class Stun : ElementEffect
    {

        [Header("Stun duration (seconds)")]
        [SerializeField] private float slowedTime;


        public override async Task Apply(IAttackable target)
        {
            

            
        }
    }
}
