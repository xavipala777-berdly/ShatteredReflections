using System.Collections.Generic;
using UnityEngine;


namespace SR_MXM
{
    [System.Serializable]
    public class RoomNode
    {
        public Vector2Int GridPos;
        public Difficulty Difficulty;
        public SO_RoomInfo RoomInfo;
        public List<DoorInfo> ConectedDoors;

        public RoomNode()
        {
            ConectedDoors = new();
        }

    }
}