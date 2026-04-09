using System;
using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "Element_SO", menuName = "Scriptable Objects/Element_SO")]
    public class Element_SO : ScriptableObject
    {
        [SerializeField] private Sprite _sprite;
        public Sprite sprite => _sprite;

        [SerializeField] private int _times;
        public int times => _times;

        [SerializeField] private int _dps;
        public int dps => _dps;

        [SerializeField] private float _timeBetween;
        public float timeBetween => _timeBetween;

        [SerializeField][ColorUsage(true, true)] private Color _color;
        public Color color => _color;

        [SerializeField] private EElement _elements;
        public EElement elements => _elements;
        /*
        [SerializeField] private EffectDefinition _effect;
        public EffectDefinition effect => _effect;*/
        //PARA CONTINUAR CON ESTO DEBO TENER EL SISTEMA DE EFECTOS

        [Flags]
        public enum EElement
        {
            None = 0, //0
            Thunder = 1 << 0, //1
            Fire = 1 << 1, //10
            Water = 1 << 2, //100

            Storm = Water | Thunder, //Aigua y Raig
        }
    }
}