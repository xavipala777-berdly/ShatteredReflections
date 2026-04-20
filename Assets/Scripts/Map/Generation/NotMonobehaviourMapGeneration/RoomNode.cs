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
        public List<Pinpan> EnemiesInRoom = new();
        public List<Pinpan> CratesInRoom = new();
        public List<Pinpan> CandlesInRoom = new();
        public GameObject Checkpoint;
        public GameObject Chest;
    }
    public struct Pinpan
    {
        public int index;
        public GameObject prefab;
    }
}