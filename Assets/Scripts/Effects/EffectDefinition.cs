using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "EffectDefinition", menuName = "Scriptable Objects/Effects/EffectDefinition")]
    public class EffectDefinition : ScriptableObject
    {
        //SerializeRefernce porque me permite hacer referencias a clases derivadas
        //SubclassSelector lo he sacado de un paquete de git, (https://github.com/mackysoft/Unity-SerializeReferenceExtensions/releases) resumidamente, es para comodidad en la interficie a la hora de poner referencias/sub referencias (subclases)
        [SerializeReference, SubclassSelector] public List<ElementEffect> Effects;
        public float Cooldown = 1f;
    }
}
