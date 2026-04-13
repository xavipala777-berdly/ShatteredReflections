using UnityEngine;

namespace SR_MXM
{
    [System.Serializable]
    public class BoolGrid
    {
        public int width = 5;
        public int height = 5;
        public bool[] cells;

        public void Init()
        {
            if (cells == null || cells.Length != width * height)
                cells = new bool[width * height];
        }

        public bool Get(int x, int y)
        {
            return cells[y * width + x];
        }

        public void Set(int x, int y, bool value)
        {
            cells[y * width + x] = value;
        }
    }
}
