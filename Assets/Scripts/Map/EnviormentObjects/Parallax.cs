using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class Parallax : MonoBehaviour
    {

        [SerializeField] private List<Transform> parallaxTransforms= new();
        private List<SpriteRenderer> parallaxSpritesrenderers = new();
        private Camera mainCamera;
        [SerializeField] private SO_MapInfo mapInfo;

        private float mapVerticalSize; 
        private float mapHorizontalSize; 
        [SerializeField] private float startMovingMultiplayer;
        [SerializeField] private float stepSize;
        private List<MaterialPropertyBlock> msb = new();

        private static readonly int SpeedShader = Shader.PropertyToID("_Speed");
        private static readonly int PositionShader = Shader.PropertyToID("_Position");
        public List<Material> paralaxMaterial = new();

        void Awake()
        {
        }

        void Start()
        {
            foreach (Transform t in parallaxTransforms)
            {
                var mat = t.GetComponent<SpriteRenderer>();
                parallaxSpritesrenderers.Add(mat);
                mat.SetMaterials(paralaxMaterial);
                msb.Add(new MaterialPropertyBlock());
            }
            mainCamera = Camera.main;
            mapVerticalSize = mapInfo.MatrixMapSizeY * 10;
            mapHorizontalSize = mapInfo.MatrixMapSizeX * 10;
        }

        void LateUpdate()
        {
            UpdateParallax();

            for (int i = 0; i < parallaxSpritesrenderers.Count; i++)
            {
                SpriteRenderer juan = parallaxSpritesrenderers[i];
                juan.SetPropertyBlock(msb[i]);
            }
        }

        private void UpdateParallax()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                return;
            }

            var cameraPos = new Vector2(mainCamera.transform.position.x, mainCamera.transform.position.y);
            this.transform.position = cameraPos;
            
            for (int i = 0; i < parallaxSpritesrenderers.Count; i++) 
            {
                parallaxTransforms[i].localPosition = new Vector2(0, -mapVerticalSize+(i*-cameraPos.y-mapVerticalSize));
                msb[i].SetFloat(SpeedShader, 0.2f*i*i);
                msb[i].SetFloat(PositionShader,cameraPos.x/mapHorizontalSize);
            }
        }

    }
}

