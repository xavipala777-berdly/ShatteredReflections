using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "Crafts", menuName = "Scriptable Objects/Crafts")]
    public class Crafts : ScriptableObject
    {

        [SerializeField] private List<Input> input;
        public List<Input> InputItem => input;

        [SerializeField] private int requiredShards;
        public int RequiredShards => requiredShards;

        [SerializeField] private Output output;
        public Output OutputItem => output;


        [Serializable]
        public struct Input
        {
            [SerializeField] private ItemData itemRequirements;
            public ItemData ItemRequirements => itemRequirements;
            public int amount;
        }

        [Serializable]
        public struct Output
        {
            [SerializeField] private ItemData outputItem;
            public ItemData OutputItem => outputItem;
            public int amount;
        }

    }
}
