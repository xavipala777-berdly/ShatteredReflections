using System.Collections.Generic;
using UnityEngine;
using static SR_MXM.Element_SO;

namespace SR_MXM
{
    public class SpellElements : MonoBehaviour
    {
        public static SpellElements Instance;//signleton

        public Element_SO[] elements = new Element_SO[2];
        [SerializeField] public List<Element_SO> availableElements { get; private set; }//ElementsBase
        [SerializeField] private List<Element_SO> availableCombinations;//Combinacions
        private Dictionary<EElement, Element_SO> _elementDict;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            //DontDestroyOnLoad(gameObject);
            //Metemos todos los elementos disponibles dentro de un diccionario
            _elementDict = new();
            foreach (Element_SO element in availableElements)
            {
                _elementDict[element.elements] = element;
            }
            foreach (Element_SO element in availableCombinations)
            {
                _elementDict[element.elements] = element;
            }
        }
        //ESTE SCRIPT DEBERA AÑADIR LOS ELEMENTOS QUE SE ESTAN USANDO A LOS SPELLS


        public void AddFirstElement(Element_SO element)
        {
            elements[0] = element;
        }
        public void AddSecondElement(Element_SO element)
        {
            elements[1] = element;
        }

        public void ClearList()
        {
            elements[0] = null;
            elements[1] = null;
        }

        public Element_SO FuseElements()
        {
            if (elements[0] == null || elements[1] == null) return null;
            //Si la combinacion de los elementos esta en el diccionario devuelve el elemento mezclado
            EElement fusion = elements[0].elements;
            fusion |= elements[1].elements;

            if (_elementDict.TryGetValue(fusion, out Element_SO el))
            {
                Debug.Log(el.name);
                return el;
            }

            Debug.LogWarning("No hay ninguna mezcla asignada a esta combinacion, jiji");

            //return _elementDict[EElement.Chistorra];//Este en la version finalisima del juego seria la Chistorra
            return null;//Este en la version finalisima del juego seria la Chistorra
        }
    }
}
