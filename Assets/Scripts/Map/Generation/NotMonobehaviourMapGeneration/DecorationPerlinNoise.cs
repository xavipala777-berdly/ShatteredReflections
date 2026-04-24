using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class DecorationPerlinNoise
    {

        public bool isVerbose;

        private float scale = 100f;

        private float[,] perlinDiff;

        private int rows;
        private int cols;

        private float seed;

        public DecorationPerlinNoise(int rows, int cols)
        {
            this.rows = rows*10;
            this.cols = cols*10;
        }

        public void StartGeneration(float seed)
        {
            perlinDiff = new float[rows, cols];
            this.seed = seed;
        }

        public float GetNoise(int x, int y)
        {
            float xCoord = (seed + x) / rows * scale;
            float yCoord = (seed + y) / cols * scale;
            float noise = Mathf.PerlinNoise(xCoord, yCoord);
            perlinDiff[y, x] = noise;
            //Debug.Log("X:" + x + " Y:" + y+" Noise: "+noise);
            return noise;
        }
    }
}
