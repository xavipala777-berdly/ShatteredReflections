using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class SpellElements : MonoBehaviour
    {
        public static SpellElements Instance;//signleton

        [SerializeField] private List<Element_SO> elements;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        //ESTE SCRIPT DEBERA AÑADIR LOS ELEMENTOS QUE SE ESTAN USANDO A LOS SPELLS

    }
}
