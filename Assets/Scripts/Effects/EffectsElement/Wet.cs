using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.EventSystems.EventTrigger;

namespace SR_MXM
{
    [Serializable]
    public class Wet : ElementEffect
    {
        [Header("Cantidad de reduccion de velocidad aplicada")]
        [SerializeField] private int slowQuantity;

        [Header("Durante cuanto tiempo se queda realentizado")]
        [SerializeField] private int slowedTime;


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
