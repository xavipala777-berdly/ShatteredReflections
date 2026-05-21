using System;
using UnityEngine;
using UnityEngine.VFX;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "Element_SO", menuName = "Scriptable Objects/Elements/Element_SO")]
    public class Element_SO : ScriptableObject
    {
        [SerializeField] private Sprite _sprite;
        public Sprite sprite => _sprite;

        [SerializeField] private int _extraDMG;
        public int ExtraDMG => _extraDMG;

        [SerializeField] private float _extraCooldown;
        public float ExtraCooldown => _extraCooldown;

        [SerializeField][ColorUsage(true, true)] private Color _color;
        public Color color => _color;

        [SerializeField] private EElement _elements;
        public EElement elements => _elements;

        [SerializeField] private EffectDefinition _effect;
        public EffectDefinition effect => _effect;

        [SerializeField] private float _manaUsageMultiplier;
        public float ManaUsageMultiplier => _manaUsageMultiplier;

        [SerializeField] private VisualEffectAsset _vfx;
        public VisualEffectAsset Vfx => _vfx;

        public void ApplyEffects(IAttackable attackable)
        {
            effect.Effects.ForEach(k => k.Apply(this, attackable));
        }

        //Con esto podemos cambiar el comportamniento de alguinos elementos algo mas complejos
        public virtual void OnSpellCast(Spell spell, PlayerStats ps, Vector3 targetPos)
        {}
    }
    [Flags]
    public enum EElement
    {
        Chistorra = 0, //0
        Thunder = 1 << 0, //1
        Fire = 1 << 1, //10
        Water = 1 << 2, //100
        Projection = 1 << 3, //1000

        Storm = Water | Thunder, //Aigua y Raig
    }
}