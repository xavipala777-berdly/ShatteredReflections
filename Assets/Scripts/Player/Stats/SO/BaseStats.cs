using UnityEngine;


namespace SR_MXM
{
    [CreateAssetMenu(fileName = "BaseStats", menuName = "Scriptable Objects/Stats/BaseStats")]
    public class BaseStats : ScriptableObject
    {
        [SerializeField] private int _attack = 10;
        public int Attack => _attack;
        [SerializeField] private int _defense = 5;
        public int Defense => _defense;
        [SerializeField] private int _maxHP = 100;
        public int MaxHP => _maxHP;
        [SerializeField] private int _maxMP = 50;
        public int MaxMP => _maxMP;
    }
}