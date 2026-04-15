using System;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class DifficultyPerlinNoise
    {

        public bool isVerbose;

        private float scale = 7f;

        private float[,] perlinDiff;

        private int rows;
        private int cols;

        private float seedX;
        private float seedY;

        public DifficultyPerlinNoise(int rows, int cols)
        {
            this.rows = rows;
            this.cols = cols;
        }

        public void StartGeneration(float seedX, float seedY)
        {
            perlinDiff = new float[rows, cols];
            this.seedX = seedX;
            this.seedY = seedY;
        }

        public Difficulty CalculateDifficulty(int x, int y)
        {
            Debug.Log("X:" + x + " Y:" + y);
            float xCoord = (seedX + x) / rows * scale;
            float yCoord = (seedY + y) / cols * scale;
            float noise = Mathf.PerlinNoise(xCoord, yCoord);
            perlinDiff[y, x] = noise;
            Debug.Log(noise);
            return ChooseType(noise);
        }


        private Difficulty ChooseType(float noise)
        {
            if (noise > 0.9f)
            {
                return Difficulty.MINIBOSS;
            }
            else if(noise > 0.75f)
            {
                return Difficulty.HIGH;
            }
            else if(noise > 0.55f)
            {
                return Difficulty.MID;
            }
            else if(noise > 0.3f)
            {
                return Difficulty.LOW;
            }
            else if(noise > 0.15f)
            {
                return Difficulty.PEACE;
            }
            else if(noise > 0.5f)
            {
                return Difficulty.CHEST;
            } 
            else
            {
                return Difficulty.CHECKPOINT;
            }
        }
    }
}
