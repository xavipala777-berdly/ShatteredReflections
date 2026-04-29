using UnityEngine;

namespace SR_MXM
{

    [CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private GameObject prefab;
        public GameObject Prefab => prefab;

        [SerializeField] private Sprite _icon;
        public Sprite Icon => _icon;
        [SerializeField] private string _name;
        public string Name => _name;
        [SerializeField] private string _description;
        public string Description => _description;
        [SerializeField] private RarityType _rarity;
        public RarityType Rarity => _rarity;
        [SerializeField] private float _defense;
        public float DEF => _defense;
        [SerializeField] private float _attack;
        public float ATK => _attack;
        [SerializeField] private int _extraMaxHP;
        public float ExtraMaxHP => _extraMaxHP;
        [SerializeField] private int _extraMaxMP;
        public float ExtraMaxMP => _extraMaxMP;

        [SerializeField] private int _hpRegen;
        public float HpRegen => _hpRegen;

        [SerializeField] private int _mpRegen;
        public float MpRegen => _mpRegen;

        [SerializeField] private ItemType _type;
        public ItemType Type => _type;

        [SerializeField] private TypeSpell _shape;//esto es solo por si el item es una shape
        public TypeSpell Shape => _shape;

        [SerializeField] private bool _isStackeable;
        public bool IsStackeable => _isStackeable;

        //Atributo exclusivo para la tienda
        [SerializeField] private int _price = 10;
        public int Price => _price;

    }
    public enum ItemType
    {
        Hat,
        Chest,
        Legs,
        Boots,
        Gloves,
        Consumable,
        CraftingMaterial,
        Shape
    }
    public enum RarityType
    {
        COMMON,
        UNCOMMON,
        RARE,
        EPIC,
        LEGENDARY
    }
}