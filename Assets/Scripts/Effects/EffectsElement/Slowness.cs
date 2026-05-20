using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class Slowness : ElementEffect
    {
        [Header("Speed reduction (Multiplier)")]
        [SerializeField] private float slowMultiplier;

        [Header("How many time (seconds) does it get slowed")]
        [SerializeField] private float slowedTime;


        public override async Task Apply(Element_SO _, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            if (b.TryGetComponent<EnemyController>(out EnemyController e))
            {
                e.ChangeSpeed(slowMultiplier);
                e.ChangeColor(Color.blue);

                await Awaitable.WaitForSecondsAsync(slowedTime);

                e.ReturnColor();
                e.ReturnToNormalSpeed();
            }

        }
    }
}
