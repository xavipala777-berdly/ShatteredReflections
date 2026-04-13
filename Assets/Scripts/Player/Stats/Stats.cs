using SR_MXM;
using UnityEngine;

namespace SR_MXM
{
    public class Stats
    {

        readonly StatsMediator mediator;
        readonly BaseStats baseStats;

        public StatsMediator Mediator => mediator;

        public int Attack
        {
            get
            {
                var q = new Query(StatType.Attack, baseStats.Attack);
                mediator.PerformQuery(this, q);
                return q.Value;
            }
        }
        public int Defense
        {
            get
            {
                var q = new Query(StatType.Defense, baseStats.Defense);
                mediator.PerformQuery(this, q);
                return q.Value;
            }
        }
        public int MaxHP
        {
            get
            {
                var q = new Query(StatType.MaxHP, baseStats.MaxHP);
                mediator.PerformQuery(this, q);
                return q.Value;
            }
        }
        public int MaxMp
        {
            get
            {
                var q = new Query(StatType.MaxMP, baseStats.MaxMP);
                mediator.PerformQuery(this, q);
                return q.Value;
            }
        }

        public Stats(StatsMediator mediator, BaseStats baseStats)
        {
            this.mediator = mediator;
            this.baseStats = baseStats;
        }

        public override string ToString()
        {
            return "Attack: " + Attack + ", Defense: " + Defense + ", MaxHP: " + MaxHP + ", MaxMP: " + MaxMp;
        }
    }
    public enum StatType
    {
        MaxHP,
        MaxMP,
        Attack,
        Defense
    }
}