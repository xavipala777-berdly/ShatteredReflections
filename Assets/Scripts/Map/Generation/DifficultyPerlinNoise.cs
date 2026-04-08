using System;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class DifficultyPerlinNoise : MonoBehaviour
    {

        public bool isVerbose;

        public float scale = 1.0F;

        private Texture2D noiseTex;
        private Color[] pix;
        private Renderer rend;

        [SerializeField] private float[,] perlinDiff;

        [SerializeField] private int rows;
        [SerializeField] private int cols;

        [SerializeField] private int posX;
        [SerializeField] private int posY;

        [SerializeField] private InputActionReference amagaPerlin;

        private bool perlinAmagat;

        public float seedX;
        public float seedY;

        void Start()
        {
            StartGeneration();
            CalculateNoise();
        }

        private void StartGeneration()
        {
            perlinDiff = new float[rows, cols];



            seedX = UnityEngine.Random.Range(0f, 9999f);
            seedY = UnityEngine.Random.Range(0f, 9999f);

            rend = GetComponent<Renderer>();

            noiseTex = new Texture2D(rows, cols);
            pix = new Color[noiseTex.width * noiseTex.height];
            rend.material.mainTexture = noiseTex;

            amagaPerlin.action.performed += amagar;
        }

        private void amagar(InputAction.CallbackContext context)
        {
            if (perlinAmagat)
            {
                perlinAmagat = false;
                gameObject.SetActive(true);
                return;
            }
            perlinAmagat = true;
            gameObject.SetActive(false);
        }

        [ContextMenu("Gen")]
        void gen()
        {
            StartGeneration();
            CalculateNoise();
        }

        void CalculateNoise()
        {
            for (int y = 0; y < noiseTex.height; y++)
            {
                for (int x = 0; x < noiseTex.width; x++)
                {
                    float xCoord = (seedX + posX + x) / noiseTex.width * scale;
                    float yCoord = (seedY + posY + y) / noiseTex.height * scale;
                    float noise = Mathf.PerlinNoise(xCoord, yCoord);
                    perlinDiff[y, x] = noise;
                    pix[y * noiseTex.width + x] = new Color(noise, noise, noise);
                    ChooseType(noise);
                }
            }

            noiseTex.SetPixels(pix);
            noiseTex.Apply();
        }


        public void ChooseType(float noise)
        {
            if (!isVerbose) return ;
            if (noise < 0.2)
            {
                Debug.Log("Cofre");
            }else if(noise < 0.4)
            {
                Debug.Log("Descans");
            }
            else if (noise < 0.6)
            {
                Debug.Log("Enemy Suau");
            }
            else if (noise < 0.8)
            {
                Debug.Log("Enemy Dur");
            }
            else if (noise < 1)
            {
                Debug.Log("BOSS");
            }
        }

        void Update()
        {
        }
    }
}
