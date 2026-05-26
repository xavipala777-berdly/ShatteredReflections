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
        public RoomInstance roomInstatiated;
        public bool hasCheckpoint = false;
        public bool isLastInBranch = false;
        public List<DoorInfo> ConectedDoors = new();
        public List<GameObjectSpawnIndex> EnemiesInRoom = new();
        public List<GameObjectSpawnIndex> CratesInRoom = new();
        public List<GameObjectSpawnIndex> CandlesInRoom = new();
        public GameObject Checkpoint;
        public GameObject Chest;
    }
    public struct GameObjectSpawnIndex
    {
        public int index;
        public GameObject prefab;
    }
}