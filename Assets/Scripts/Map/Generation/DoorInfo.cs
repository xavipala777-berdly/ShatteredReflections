using UnityEngine;

namespace SR_MXM
{
    [System.Serializable]
    public class DoorInfo
    {
        public Direction direction;
        public Vector2Int position;
        
        public DoorInfo(Direction direction, Vector2Int position)
        {
            this.direction = direction;
            this.position = position;
        }
    }
}