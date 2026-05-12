using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "TypeSpell", menuName = "Scriptable Objects/Shape/TypeSpell")]
    public class TypeSpell : ScriptableObject
    {
        [SerializeField] private Sprite _icon;
        public Sprite Icon => _icon;

        [SerializeField] private SpellShape _spellShape;
        public SpellShape SpellShape => _spellShape;

        [SerializeField] private GameObject _prefab;
        public GameObject Prefab => _prefab;

        [SerializeField] private float _speed;
        public float Speed => _speed;

        [SerializeField] private float _damage;
        public float Damage => _damage;

        [SerializeField] private float _cooldown;//En segons
        public float Cooldown => _cooldown;

        [SerializeField] private int _manaUsage;
        public int ManaUsage => _manaUsage;

        [SerializeField] private float _lifeTime;//En segons
        public float LifeTime => _lifeTime;
    }
    public enum SpellShape
    {
        Direct,
        Heavy
    }
}