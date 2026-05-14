using UnityEngine;

using System.Collections.Generic;


namespace SR_MXM
{
    [CreateAssetMenu(fileName = "NuevaFase", menuName = "Boss/FaseConfig")]
    public class BossPhase_SO : ScriptableObject
    {
        public string nombreFase;
        public Vector2 areaSize;
        public bool esFase2; 
        public List<BossAttackType> ataquesDisponibles;
        public float cooldownMin = 2f;
        public float cooldownMax = 4f;
    }
}