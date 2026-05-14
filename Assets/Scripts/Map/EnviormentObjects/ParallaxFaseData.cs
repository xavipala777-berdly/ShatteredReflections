using UnityEngine;



namespace SR_MXM
{
    [CreateAssetMenu(fileName = "NuevaFaseParallax", menuName = "Parallax/Fase Data")]
    public class ParallaxFaseData : ScriptableObject
    {
        
        public Texture2D[] texturasFase = new Texture2D[6];
    }
}