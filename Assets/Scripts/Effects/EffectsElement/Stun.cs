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
        [SerializeField] private float stunnedTime;


        public override async Task Apply(Element_SO element, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            if(b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                e.ChangeSpeed(0);

                e.ChangeColor(Color.yellow);

                await Awaitable.WaitForSecondsAsync(stunnedTime);

                e.ReturnColor();

                e.ReturnToNormalSpeed();
            }



        }
    }
}
