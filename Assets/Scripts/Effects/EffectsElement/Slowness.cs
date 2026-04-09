using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class Slowness : ElementEffect
    {
        [Header("Speed reduction")]
        [SerializeField] private int slowQuantity;

        [Header("How many time (seconds) does it get slowed")]
        [SerializeField] private float slowedTime;


        public override async Task Apply(IAttackable target)
        {
            
                /*if (enemy.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent))
                {
                    agent.speed -= slowQuantity;
                    //Sirve para hacer el waitforseconds pero sin la corrutina ni que unity se quede pillado
                    await Task.Delay((int)(slowedTime * 1000));
                    agent.speed += slowQuantity;
                }*/
            
        }
    }
}
