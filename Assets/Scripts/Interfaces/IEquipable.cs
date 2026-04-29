using UnityEditor;
using UnityEngine;

namespace SR_MXM
{

    public interface IEquipable
    {
        StatModifier GetStatModifier();
    }

    /// <summary>
    /// ESTO ES UN EJEMPLO MUY BREVE DE INVENTARIO PARA USAR EL SISTEMA DE STATS
    /// </summary>
    public class Inventario: MonoBehaviour
    {
        [SerializeField] BaseStats baseStats;
        public Stats stats;
        private void Awake()
        {
            stats = new Stats(new StatsMediator(), baseStats);

        }
        public void Equip(IEquipable equipable)
        {
            stats.Mediator.AddModifier(equipable.GetStatModifier());
        }
        public void Unequip(IEquipable equipable)
        {
            equipable.GetStatModifier().MarkedForRemoval = true;
        }
    }
    

    /// <summary>
    /// EJEMPLO DE ITEM
    /// </summary>
    public class HatMagic : IEquipable
    {
        StatModifier hatModifier = new BasicStatModifier(StatType.Defense, 10, x => x + 1);

        public StatModifier GetStatModifier() => hatModifier;
    }
}