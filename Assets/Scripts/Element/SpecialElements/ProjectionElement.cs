using UnityEngine;

namespace SR_MXM
{
    public class ProjectionElement : Element_SO
    {
        public override void OnSpellCast(Spell spell, PlayerStats ps, Vector3 targetPos)
        {
            spell.StartProjectionDash(targetPos);
        }
    }
}
