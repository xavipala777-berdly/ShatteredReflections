using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM {
    public interface IRoom
    {
        public Vector2Int GetGridPosition();
        public Vector2 GetWorldPosition();
        public List<RoomDoorBehaviour> GetAllDoorBehaviours();
        public List<RoomTrapBehaviour> GetAllTrapBehaviour();
        public List<Transform> GetAllEnemySpawnpoints();
        //public List<Transform> GetAllEnemySpawnpoints();
        


    }
}
