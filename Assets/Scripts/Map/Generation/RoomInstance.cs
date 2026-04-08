using System.Collections.Generic;
using UnityEngine;


namespace SR_MXM
{
    [System.Serializable]
    public class RoomInstance
    {
        public Vector2Int GridPos;
        public int Difficulty;
        public SO_RoomInfo RoomInfo;
        public List<DoorInfo> ConectedDoors;

        public RoomInstance()
        {
            ConectedDoors = new();
        }

    }
}