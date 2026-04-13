using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM {
    public interface IRoom
    {
        public Vector2Int GetGridPosition();
        public Vector2 GetWorldPosition();
        public List<DoorInfo> GetAllDoors();
        public List<DoorInfo> GetConectedDoors();
        public List<DoorInfo> GetAvailableDoors();

    }
}
