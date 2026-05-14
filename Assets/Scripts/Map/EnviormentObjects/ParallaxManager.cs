using PrimeTween;
using UnityEngine;

namespace SR_MXM
{
    public class ParallaxManager : MonoBehaviour
    {
        [Header("Referencias de Capas")]
        [SerializeField] private Renderer[] layerRenderers;
        [SerializeField] private float[] speeds;
        [SerializeField] private ParallaxFaseData[] fases;
        [SerializeField] private SpriteRenderer frontFlash;

        private Material[] materials;
        private Vector2[] offsets;
        private int currentFaseIndex = 0;

        [SerializeField] private MissatgeGlobal _eventChangeBackground;

        private void OnEnable()
        {
            _eventChangeBackground.OnEvent += SiguienteFase;
        }

        private void OnDisable()
        {
            _eventChangeBackground.OnEvent -= SiguienteFase;
        }
        void Start()
        {
            
            materials = new Material[layerRenderers.Length];
            offsets = new Vector2[layerRenderers.Length];

            for (int i = 0; i < layerRenderers.Length; i++)
            {
           
                materials[i] = layerRenderers[i].material;
                offsets[i] = materials[i].mainTextureOffset;
            }

         
            CambiarFase(0);
        }

        void Update()
        {
            for (int i = 0; i < materials.Length; i++)
            {
            
                offsets[i].x += speeds[i] * Time.deltaTime;
                materials[i].mainTextureOffset = offsets[i];
            }
        }

        [ContextMenu("Change Background")]
        public void SiguienteFase()
        {
            if (fases == null || fases.Length == 0) return;

            currentFaseIndex = (currentFaseIndex + 1) % fases.Length;
            CambiarFase(currentFaseIndex);
        }

        private void CambiarFase(int index)
        {
            if (index >= fases.Length || materials == null) return;
           

            for (int i = 0; i < layerRenderers.Length; i++)
            {
                
                materials[i].mainTexture = fases[index].texturasFase[i];
            }
        }
    }
}