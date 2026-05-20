using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class Shatter : ElementEffect
    {
        [Header("Temps en el que el seguent hit fa el doble de dmg")]
        [SerializeField] private float dmgDoubledDuration = 0.7f;

        public override async Task Apply(Element_SO _, IAttackable target)
        {
            if (target is not MonoBehaviour b) return;


            EnemyController enemy = b.GetComponent<EnemyController>();
            enemy.ChangeColor(new Color(0.7f, 0.8f, 1f));

            enemy.DoubleDMG(true);
            await Awaitable.WaitForSecondsAsync(dmgDoubledDuration);
            enemy.ReturnColor();
            enemy.DoubleDMG(false);

        }
    }
}
