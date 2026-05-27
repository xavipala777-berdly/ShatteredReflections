using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SR_MXM
{
    public class RoomInstance : MonoBehaviour//, IRoom
    {
        [SerializeField] public static List<RoomInstance> roomsWithPlayer = new();
        [SerializeField] public static List<RoomInstance> currentLoaded = new();
        [SerializeField] public static RoomInstance roomWithLateExit = null;
        private static bool verbose = false;

        [Header("Culling")]
        private Vector2Int roomSize;
        private RoomTrigger roomTrigger;
        [SerializeField] private List<RoomInstance> rinjin = new List<RoomInstance>();
        public List<RoomInstance> Rinjin => rinjin;

        [SerializeField] private List<GameObject> gameObjectsInRoom = new();
        [SerializeField] private Tilemap RoomWallsTilemap;
        [SerializeField] private RuleTile RoomRuleTile;

        [Header("Spawnpoints")]
        [SerializeField] private List<RoomDoorBehaviour> RoomDoorsBehaviours;

        [SerializeField] private List<Transform> enemiesSpawnpoints;
        public List<Transform> EnemiesSpawnpoints => enemiesSpawnpoints;
        [SerializeField] private List<Transform> cratesSpawnpoints;
        public List<Transform> CratesSpawnpoints => cratesSpawnpoints;
        [SerializeField] private List<Transform> candlesSpawnpoints;
        public List<Transform> CandlesSpawnpoints => candlesSpawnpoints;
        [SerializeField] private Transform chestSpawnpoint;
        public Transform ChestSpawnpoint => chestSpawnpoint;
        [SerializeField] private Transform checkPointSpawnpoint;
        public Transform CheckPointSpawnpoint => checkPointSpawnpoint;

        private Chest chest;
        
        [Header("Generate Room")]
        [SerializeField] private Vector2Int roomSizeGeneration;

        private void Awake()
        { 
            //if (RoomWallsTilemap == null) Debug.LogError("RoomWallsTilemap is NULL");
            //if (RoomRuleTile == null) Debug.LogError("RoomRuleTile is NULL");
            
        }
        private void Start()
        {
            roomTrigger = GetComponentInChildren<RoomTrigger>();
            roomTrigger.setTriggerSize(roomSize.x, roomSize.y);
            if (roomTrigger == null) Debug.LogError("RoomTrigger is NULL" + this.gameObject.name);
            roomTrigger.OnGameObjectEnter += AddObjectToRoom;
            roomTrigger.OnGameObjectExit += DeleteObjectToRoom;
            roomTrigger.OnPlayerEnter += OnPlayerEnterInRoom;
            roomTrigger.OnPlayerExit += OnPlayerExitTheRoom;
            
        }
        //[ContextMenu("SetPlayerInRoom")]
        private void OnPlayerEnterInRoom()
        {
            if (verbose) print($"Entra en: {this.gameObject.name}");
            if (!roomsWithPlayer.Contains(this)) roomsWithPlayer.Add(this);
            CheckActiveRinjin();
        }

        private void OnPlayerExitTheRoom()
        {
            if (verbose) print($"Sale de: {this.gameObject.name}");

            if (roomsWithPlayer.Count > 1)
            {
                roomsWithPlayer.Remove(this);
            }
            else
            {
                roomWithLateExit = this;
            }
            CheckActiveRinjin();
        }
        private static void CheckLateExit()
        {
            if (roomWithLateExit != null && roomsWithPlayer.Count > 1)
            {
                roomsWithPlayer.Remove(roomWithLateExit);
            }
        }
        public static void CheckActiveRinjin()
        {
            CheckLateExit();
            List<RoomInstance> roomsToLoad = new(roomsWithPlayer);

            foreach (RoomInstance room in roomsWithPlayer) {
                roomsToLoad.AddRange(room.Rinjin);
            }
            for (int i = currentLoaded.Count - 1; i >= 0; i--)
            {
                if (!roomsToLoad.Contains(currentLoaded[i]))
                {
                    currentLoaded[i].LoadRoom(false);
                    currentLoaded.Remove(currentLoaded[i]);
                    
                }
            }
            foreach (RoomInstance room in roomsToLoad)
            {
                if (!currentLoaded.Contains(room))
                {
                    currentLoaded.Add(room);
                    room.LoadRoom(true);
                }
            }
        }
        private void LoadRoom(bool state)
        {
            List<int> indicesToRemove = new List<int>();
            for (int i = 0; i < gameObjectsInRoom.Count; i++)
            {
                GameObject obj = gameObjectsInRoom[i];

                if (obj == null) {
                    if (verbose) Debug.Log("Ojo cuidao Load -> "+ this.name);
                    indicesToRemove.Add(i);
                    continue;
                }
                if (!state && obj.TryGetComponent(out ICulleable c))
                {
                    c.setCulled(true);
                }
                obj.SetActive(state);
            }
            for (int i = indicesToRemove.Count - 1; i >= 0; i--)
            {
                gameObjectsInRoom.RemoveAt(indicesToRemove[i]);
            }
            if (!this.gameObject.IsDestroyed()) this.gameObject.SetActive(state);
        }
        private void AddObjectToRoom(MonoBehaviour obj)
        {
            if (obj == null) return;
            if (obj is ICulleable c)
            {
                if (c.getCulled())
                {
                    c.setCulled(false);
                    return;
                }
            }
            //Debug.Log("Objeto Pa Dentro "+obj.name);
            if (gameObjectsInRoom.Contains(obj.gameObject))
            {
                return;
            }
            gameObjectsInRoom.Add(obj.gameObject);
        }
        private void DeleteObjectToRoom(MonoBehaviour obj)
        {
            if (obj == null) 
            {
                if (verbose) Debug.Log("Ojo cuidao Delete -> "+this.name);
                return;
            }
            if (!gameObjectsInRoom.Contains(obj.gameObject)) return;
            if (obj is ICulleable c)
            {
                if (c.getCulled()) return;
            }
            //Debug.Log("Objecto Pa Fuera");
            gameObjectsInRoom.Remove(obj.gameObject);
        }

        

        public void MakeDoors(List<DoorInfo> connectedDoors)
        {
            foreach (RoomDoorBehaviour doorBehaviour in RoomDoorsBehaviours)
            {
                bool doorConnected = false;
                foreach (DoorInfo cDoor in connectedDoors)
                {
                    if (doorBehaviour.DoorInfo.Equals(cDoor))
                    {
                        doorConnected = true;
                        createDoorHole(doorBehaviour.DoorInfo);
                        foreach (GameObject sp in doorBehaviour.BloquedEnviormentSpawnpoints)
                        {
                            sp.SetActive(false);
                        }
                        break;
                    }
                }
                // si esta puerta no esta en la lista de conectadas desactiva su "camino hacia la puerta"
                if (!doorConnected && doorBehaviour.DoorWay != null)
                {
                    doorBehaviour.DoorWay.SetActive(false);
                }
            }


        }
        
        // Funcion que crea un agujero en el tilemap de la habitacion a partir de una puerta
        public void createDoorHole(DoorInfo door)
        {
            //Calcular Origenes para quitar las puertas
            int originX = (door.position.x * 10) - 1; // Siempre será -1 para que destruya las tilas invisibles
            int originY = (door.position.y * 10) * -1; // Siempre es multiplicada por -1 para recorreer en cordenadas negativas 
            
            //Lo que recorrerá cada coordenada
            int lenghtY = 2;
            int lenghtX = 2;

            // Valor que se suma al origen para que se cuadre la puerta en la posición deseada
            int verticalsOrigin = 5;
            int horizontalsOrigin = 7;

            // Mirar la direccion para ver si se empieza desde las otras paredes del cubo
            if (door.direction == Direction.Right) originX += 10;
            if (door.direction == Direction.Down) originY -= 10;

            //Mirar eje es la direccion para cuadrar el tamaño del "agujero" y restar el origen a al otro eje para evitar que se descentre el agujero
            if (door.direction.IsHorizontal())
            {
                lenghtY = 3;
                originY -= horizontalsOrigin;
            }
            else
            {
                originX += verticalsOrigin;
            }

            //Agujerear el tilemap seguyn todo lo calculado anteriormente
            for (int x = originX; x < originX + lenghtX; x++)
            {
                for (int y = originY; y > originY - lenghtY; y--)
                {
                    RoomWallsTilemap.SetTile(new Vector3Int(x, y, 0), null);
                }
            }
        }
        public void PlaceChest(GameObject parent, GameObject Chest)
        {
            if (Chest != null && chestSpawnpoint != null)
            {
                GameObject e = Instantiate(Chest, chestSpawnpoint.position, Quaternion.identity, parent.transform);
                gameObjectsInRoom.Add(e);
                Chest chest = e.GetComponentInChildren<Chest>();
                int numItems = MapGenerator.SeededRandomInt(MapController.Instance.mapInfo.minItemsChest, MapController.Instance.mapInfo.maxItemsChest+1);
                for (int i = 0; i < numItems; i++)
                {
                    ItemData itemData = MapController.Instance.mapInfo.PossibleItems[MapGenerator.SeededRandomIndex(MapController.Instance.mapInfo.PossibleItems)];
                    chest.addLoot(itemData);
                }
                chest.CheckOpened();
            }
        }

        public void PlaceCheckpoint(GameObject parent, GameObject Checkpoint)
        {
            if (Checkpoint != null && checkPointSpawnpoint != null)
            {
                GameObject e = Instantiate(Checkpoint, checkPointSpawnpoint.position, Quaternion.identity, parent.transform);
                var c = e.GetComponent<CheckPoint>();
                c.id = CheckPoint.nextId++;
                if (c.id == GameManager._instance.gameData.run.checkpointId)
                {
                    GameManager._instance.LastCheckpointChecked = c;
                    MapController.Instance.checkPointToSpawn = c;
                    MapController.Instance.roomToSpawn = this;
                }
                gameObjectsInRoom.Add(e);
            }
        }

        public void PlaceCandles(GameObject parent, List<GameObjectSpawnIndex> candles)
        {
            foreach (GameObjectSpawnIndex candle in candles)
            {
                if (CandlesSpawnpoints[candle.index].gameObject.activeSelf)
                {
                    GameObject e = Instantiate(candle.prefab, CandlesSpawnpoints[candle.index].position, Quaternion.identity, parent.transform);
                    var c = e.GetComponent<Candle>();
                    bool destroyed = c.CheckDestroyed();
                    if (!destroyed) gameObjectsInRoom.Add(e);
                }
            }
        }

        public void PlaceCrates(GameObject parent, List<GameObjectSpawnIndex> crateStrucutres)
        {
            foreach (GameObjectSpawnIndex crate in crateStrucutres)
            {
                if (CratesSpawnpoints[crate.index].gameObject.activeSelf)
                {
                    GameObject e = Instantiate(crate.prefab, CratesSpawnpoints[crate.index].position, Quaternion.identity, parent.transform);
                    Crate[] cratesInStructure = e.GetComponentsInChildren<Crate>();
                    foreach (Crate c in cratesInStructure)
                    {
                        if (MapGenerator.SeededRandomInt(0, 100) < MapController.Instance.mapInfo.itemInCratesSpawnRate)
                        {
                            Crate cToLoot = cratesInStructure[MapGenerator.SeededRandomIndex(cratesInStructure)];
                            ItemData itemData = MapController.Instance.mapInfo.PossibleItems[MapGenerator.SeededRandomIndex(MapController.Instance.mapInfo.PossibleItems)];
                            cToLoot.addLoot(itemData);
                        }

                        bool destroyed = c.CheckDestroyed();
                        if (!destroyed)
                        {
                            c.gameObject.transform.parent = parent.transform;
                            c.gameObject.SetActive(false);
                            gameObjectsInRoom.Add(c.gameObject);
                        }
                        else
                        {
                            Debug.Log("Crate removed from save");
                        }
                    }
                    Destroy(e);
                }
            }
        }

        public void PlaceEnemies(GameObject parent, List<GameObjectSpawnIndex> enemies)
        {
            foreach (GameObjectSpawnIndex enemy in enemies)
            {
                //if (EnemiesSpawnpoints[enemy.index].gameObject.activeSelf)
                GameObject e = Instantiate(enemy.prefab, EnemiesSpawnpoints[enemy.index].position, Quaternion.identity, parent.transform);
                var pinpan = e.GetComponent<EnemyController>();
                pinpan.id = EnemyController.nextId++;
                if (EnemyController.killedIds.Contains(pinpan.id))
                {
                    Debug.Log("Destroyed enemiy for saved game with Id "+pinpan.id);
                    Destroy(pinpan);
                }
                else
                {
                    e.gameObject.transform.parent = parent.transform;
                    e.gameObject.SetActive(false);
                    gameObjectsInRoom.Add(e);
                }
            }
        }

        public void ClearSpawnPoints()
        {
            foreach (Transform t in EnemiesSpawnpoints) Destroy(t.gameObject);
            foreach (Transform t in CratesSpawnpoints) Destroy(t.gameObject);
            foreach (Transform t in CandlesSpawnpoints) Destroy(t.gameObject);
            if (chestSpawnpoint != null) Destroy(chestSpawnpoint.gameObject);
            if (checkPointSpawnpoint != null) Destroy(checkPointSpawnpoint.gameObject);
        }

        [ContextMenu("Generate Room")]
        private void GenerateRoom()
        {
            for (int x = 0; x < roomSizeGeneration.x*10; x++)
            {
                for (int y = -1; y >= roomSizeGeneration.y*-10; y--)
                {
                    if (x == 0 || x == (roomSizeGeneration.x * 10) - 1 || y == -1 || y == (roomSizeGeneration.y * -10))
                    {
                        RoomWallsTilemap.SetTile(new Vector3Int(x, y, 0), RoomRuleTile);
                    }
                }
            }
        }
        
        public void SetRoomSize(int width, int height)
        {
            roomSize = new Vector2Int(width, height);
        }
    }
    [Serializable]
    public struct RoomDoorBehaviour
    {
        //info de la puerta -> direccion y posicion
        public DoorInfo DoorInfo;
        // GameObject Padre de el camino que se crea cuando cuando la puerta esta abierta
        public GameObject DoorWay;
        // GameObjects de los spawnpoints de objetos de entorno que no pueden aparecer cuando la puerta esta abierta
        public GameObject[] BloquedEnviormentSpawnpoints;
    }
    [Serializable]
    public struct RoomTrapBehaviour
    {
        // Trampa como tal
        public GameObject TrapGameObject;
        // Camino obligatorio para poder esquivarla
        public GameObject TrapWay;
    }
}