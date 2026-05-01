using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "Crafts", menuName = "Scriptable Objects/Crafts")]
    public class Crafts : ScriptableObject
    {

        [SerializeField] private List<CraftInputEntry> input;
        public List<CraftInputEntry> InputItem => input;

        [SerializeField] private int requiredShards;
        public int RequiredShards => requiredShards;

        [SerializeField] private CraftOutputEntry output;
        public CraftOutputEntry OutputItem => output;


        [Serializable]
        public struct CraftInputEntry
        {
            [SerializeField] private ItemData itemRequirements;
            public ItemData ItemRequirements => itemRequirements;
            public int amount;
        }

        [Serializable]
        public struct CraftOutputEntry
        {
            [SerializeField] private ItemData outputItem;
            public ItemData OutputItem => outputItem;
            public int amount;
        }

    }
}
