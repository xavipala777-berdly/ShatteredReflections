using SR_MXM;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class StatsMediator
    {
        readonly LinkedList<StatModifier> _mods = new LinkedList<StatModifier>();

        public event EventHandler<Query> Queries;
        public void PerformQuery(object sender, Query query) => Queries?.Invoke(sender, query);

        public void AddModifier(StatModifier modifier)
        {
            _mods.AddLast(modifier);
            Queries += modifier.Handle;

            modifier.OnDispose += _ =>
            {
                _mods.Remove(modifier);
                Queries -= modifier.Handle;
            };
        }

        public void Update(float deltatime)
        {
            //Actualizar todos los modificacdores con deltaTime
            var node = _mods.First;
            while (node != null)
            {
                var modifier = node.Value;
                modifier.Update(deltatime);
                node = node.Next;
            }

            //Eliminar todos los que hayan acabado
            /*node = _mods.Last;
            while (node != null)
            {
                var nextNode = node.Next;
                if (node.Value.MarkedForRemoval)
                {
                    node.Value.Dispose();
                }
                node = nextNode;
            }*/
        }

    }

    public class Query
    {
        public readonly StatType StatType;
        public int Value;

        public Query(StatType statType, int value)
        {
            StatType = statType;
            Value = value;
        }
    }
}