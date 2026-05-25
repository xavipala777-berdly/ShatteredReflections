using PrimeTween;
using UnityEngine;

namespace SR_MXM
{
    public class ParallaxManager : MonoBehaviour
    {
        [Header("Layers")]
        [SerializeField] private Renderer[] layerRenderers;
        [SerializeField] private float[] speeds;
        [SerializeField] private ParallaxFaseData[] fases;

        [Header("Flashbang")]
        [SerializeField] private SpriteRenderer frontFlash;
        [SerializeField] private float flashDuration = 0.25f; 

        private Material[] materials;
        private Vector2[] offsets;
        private int currentFaseIndex = 0;

        [SerializeField] private MissatgeGlobal _eventChangeBackground;

        [Header("Audio")]
        [SerializeField] private SoundData _changeBackgroundSFX;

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

            
            if (frontFlash != null)
            {
                Color c = frontFlash.color;
                c.a = 0;
                frontFlash.color = c;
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
            if (fases == null || fases.Length == 0 || frontFlash == null) return;

       
            Sequence.Create()
            
                .Group(Tween.Alpha(frontFlash, startValue: 0, endValue: 1, duration: flashDuration))
           
                .ChainCallback(() => {
                    currentFaseIndex = (currentFaseIndex + 1) % fases.Length;
                    CambiarFase(currentFaseIndex);
                    SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_changeBackgroundSFX).WithRandomPitch().Play();

                })
                .Chain(Tween.Alpha(frontFlash, startValue: 1, endValue: 0, duration: flashDuration));
        }

        private void CambiarFase(int index)
        {
            if (index >= fases.Length || materials == null) return;

            for (int i = 0; i < layerRenderers.Length; i++)
            {
                if (i < fases[index].texturasFase.Length)
                {
                    materials[i].mainTexture = fases[index].texturasFase[i];
                }
            }
        }
    }
}