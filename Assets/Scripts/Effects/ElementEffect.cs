using System;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public abstract class ElementEffect
    {
        [Header("Tiempo que tarda antes de activar el efecto")]
        public float Delay = 0f;

        //Uso Task porque principalmente al tratar de hacerlo con herencia de este estilo (Y no ser MonoBehaviour),
        //unity no me permite usar corrutinas, por eso decido hacerlo de esta otra manera
        public abstract Task Apply(Element_SO el, IAttackable target);
    }
}
