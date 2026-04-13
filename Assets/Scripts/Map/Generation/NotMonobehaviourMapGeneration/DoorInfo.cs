using System;
using UnityEngine;

namespace SR_MXM
{
    [System.Serializable]
    public class DoorInfo : IEquatable<DoorInfo>
    {
        public Direction direction;
        public Vector2Int position;
        
        public DoorInfo(Direction direction, Vector2Int position)
        {
            this.direction = direction;
            this.position = position;
        }

        public bool Equals(DoorInfo other)
        {
            if (other == null) return false;
            return (other.direction == this.direction && other.position == this.position);
        }
    }
}