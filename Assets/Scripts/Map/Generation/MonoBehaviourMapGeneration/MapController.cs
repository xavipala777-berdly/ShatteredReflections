using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

namespace SR_MXM
{
    public class MapController : MonoBehaviour
    {
        public static MapController Instance { get; private set; }

        [SerializeField] private bool isVerbose;
        [SerializeField] private bool generateInStart = false;

        [SerializeField] public int seed { get; private set; }

        public MapGenerator mapGenerator;
        [SerializeField] public SO_MapInfo mapInfo;
        private DecorationPerlinNoise decorationPerlinNoise;

        private GameObject mapRoomsParent;
        private GameObject mapExtraEnviormentParent;
        private GameObject mapEnemiesParent;
        private GameObject mapCratesParent;
        private GameObject mapCandleParent;

        [SerializeField] private Tilemap noRoomTilemap;
        [SerializeField] private Tilemap inRoomDecorationTilemap;
        [SerializeField] private Tilemap borderTilemap;

        public readonly int tilesPerUnit = 10;
        private List<RoomNode> roomsNodes;
        private List<RoomInstance> roomsInstances;

        public int checkPointToSpawnId;
        public CheckPoint checkPointToSpawn;
        public RoomInstance roomToSpawn;
        //public SaveGame saveGame;

        public Vector2 spawnPosition { get; private set; }
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                //DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(this);
            }
            

        }
        private void Start()
        {
            if (generateInStart)
            {
                GenerateNewRandomSeed();
                GenMap();
            }
        }
        public void GenerateFromSave(SaveGame saveGame)
        {
            seed = saveGame.run.seedSaved;
            
            PrepareGeneration();
            PrepareSavedGeneration(saveGame);
            GenMap();
        }
        public void GenerateNewRandomSeed()
        {
            seed = (int)DateTime.Now.Ticks;
            PrepareGeneration();
            GenMap();
        }
        private void PrepareSavedGeneration(SaveGame save)
        {
            checkPointToSpawnId = save.run.seedSaved;
            EnemyController.killedIds.AddRange(save.run.KilledEnemiesIds);
            Candle.destroyedIds.AddRange(save.run.DestroyedCandleIds);
            Crate.destroyedIds.AddRange(save.run.DestroyedCratesIds);
            Chest.openedIds.AddRange(save.run.OpenedChestsIds);

        }
        private void PrepareGeneration()
        {
            checkPointToSpawn = null;
            CheckPoint.nextId = 0;
            EnemyController.nextId = 0;
            EnemyController.killedIds.Clear();
            Candle.nextId = 0;
            Candle.destroyedIds.Clear();
            Crate.nextId = 0;
            Crate.destroyedIds.Clear();
            Chest.nextId = 0;
            Chest.openedIds.Clear();
            mapGenerator = new MapGenerator(mapInfo, seed);
            decorationPerlinNoise = new DecorationPerlinNoise(mapInfo.MatrixMapSizeX, mapInfo.MatrixMapSizeY);
            decorationPerlinNoise.GenerateNoise(seed / 100);
            if (isVerbose) Debug.Log("Seed: " + seed);
        }
        private async void InstantiateMap()
        {
            // Destruir el mapa anterior si existe
            if (mapRoomsParent != null) Destroy(mapRoomsParent);
            if (mapExtraEnviormentParent != null) Destroy(mapExtraEnviormentParent);
            if (mapEnemiesParent != null) Destroy(mapEnemiesParent);
            if (mapCratesParent != null) Destroy(mapCratesParent);
            if (mapCandleParent != null) Destroy(mapCandleParent);

            mapRoomsParent = new GameObject("Map");
            mapRoomsParent.transform.SetParent(transform, false);

            mapExtraEnviormentParent = new GameObject("Other");
            mapExtraEnviormentParent.transform.SetParent(transform, false);

            mapEnemiesParent = new GameObject("Enemies");
            mapEnemiesParent.transform.SetParent(transform, false);

            mapCratesParent = new GameObject("Crates");
            mapCratesParent.transform.SetParent(transform, false);
            
            mapCandleParent = new GameObject("Candles");
            mapCandleParent.transform.SetParent(transform, false);

            InterpretateMap();

            await CreateRooms();

            await CreateMapBorders();

            await SetRinjin();

            transform.position = new Vector3(transform.position.x, transform.position.y+mapInfo.MatrixMapSizeY*10);
            
            if (checkPointToSpawn == null)
            {
                spawnPosition = mapGenerator.startRoom.roomInstatiated.CheckPointSpawnpoint.transform.position;
                roomToSpawn = mapGenerator.startRoom.roomInstatiated;
            }
            else
            {
                spawnPosition = checkPointToSpawn.transform.position;
            }

            RoomInstance.roomWithLateExit = null;
            RoomInstance.roomsWithPlayer.Clear();
            RoomInstance.currentLoaded.Clear();
            RoomInstance.roomsWithPlayer.Add(roomToSpawn);
            RoomInstance.CheckActiveRinjin();
        }

        public void CheetosTpPlayerEnd()
        {
            RoomInstance.roomsWithPlayer.Add(mapGenerator.bossRoom.roomInstatiated);
            PlayerMegaSingleton.Instance.transform.position = mapGenerator.bossRoom.roomInstatiated.transform.position - new Vector3(1 , 17, 0);
        }
        private void UnloadRooms()
        {
            foreach (RoomInstance rooms in roomsInstances)
            {
                rooms.gameObject.SetActive(false);
            }
            mapGenerator.startRoom.roomInstatiated.gameObject.SetActive(true);
            RoomInstance.roomsWithPlayer.Add(mapGenerator.startRoom.roomInstatiated);
        }

        private async void InterpretateMap()
        {
            // Limpiar mapa y refs
            roomsNodes = new();
            roomsInstances = new();
            noRoomTilemap.ClearAllTiles();
            inRoomDecorationTilemap.ClearAllTiles();
            borderTilemap.ClearAllTiles();

            int bottomRoomIndex = GetBottomRoomIndex();
            
            Debug.Log("BtomIndex = " + bottomRoomIndex);
            // Recojer las instancias de habitaciones del mapa generado
            for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
            {
                bool placingStructure = false;
                for (int y = 0; y < mapInfo.MatrixMapSizeY; y++)
                {

                    // Recoger la instancia de la sala siempre y cuando no la hayamos recogido ya
                    if (mapGenerator.MapMatrix[x, y] != null)
                    {
                        PlaceRoomDecorationBackground(x, y);
                        if (!placingStructure) placingStructure = true;
                        if (!roomsNodes.Contains(mapGenerator.MapMatrix[x, y])) roomsNodes.Add(mapGenerator.MapMatrix[x, y]);
                    }
                    // si no hay sala crear una tile de relleno
                    else if (mapGenerator.MapMatrix[x, y] == null && placingStructure && y < bottomRoomIndex+3)
                    {
                        PlaceNoRoomBlock(x, y);        
                        if (bottomRoomIndex >= mapInfo.MatrixMapSizeY - 2 && y == mapInfo.MatrixMapSizeY-1)
                        {
                            PlaceNoRoomBlock(x, y+1);
                            PlaceNoRoomBlock(x, y+2);
                        }
                    }
                }
            }
        }
        private async Awaitable CreateMapBorders()
        {
            int bottomRoomIndex = GetBottomRoomIndex();
            for (int x = -1; x <= mapInfo.MatrixMapSizeX; x++)
            {
                List<Direction> directions = new();
                for (int y = -1; y <= mapInfo.MatrixMapSizeY; y++)
                {
                    if (mapGenerator.IsInsideMap(x, y) && mapGenerator.MapMatrix[x, y] != null)
                    {
                        break;
                    }
                    foreach (Direction direction in directions)
                    {
                        PlaceMapBorder(x, y, direction);
                    }
                    for (int lx = x - 1; lx <= x + 1; lx++)
                    {
                        for (int ly = y; ly <= y + 1; ly++)
                        {
                            if (mapGenerator.IsInsideMap(lx, ly) && mapGenerator.MapMatrix[lx, ly] != null)
                            {
                                if ((ly != y) != (lx != x))
                                {
                                    Direction direction = DirectionExtensions.vector2IntToDirection(new Vector2Int(lx - x, ly - y));
                                    PlaceMapBorder(x, y, direction);
                                    directions.Add(direction);
                                }
                            }
                        }

                    }
                }
            }
        }
        private void PlaceMapBorder(int x, int y, Direction direction)
        {
            int originX = (x * 10);
            int originY = (y * -10);

            if (direction == Direction.Right) originX += tilesPerUnit - 1;
            if (direction == Direction.Down) originY -= -9;

            if (direction.IsHorizontal())
            {
                for (int i = 0; i < tilesPerUnit; i++)
                {
                    borderTilemap.SetTile(new Vector3Int(originX, originY - i, 0), mapInfo.mapBorderRuletile);
                    if (direction == Direction.Left)
                    {
                        borderTilemap.SetTile(new Vector3Int(originX-1, originY - i, 0), mapInfo.mapBorderRuletile);
                    }
                    else if (direction == Direction.Right)
                    {
                        borderTilemap.SetTile(new Vector3Int(originX+1, originY - i, 0), mapInfo.mapBorderRuletile);
                    }
                }
            }
            else
            {
                for (int i = 0; i < tilesPerUnit; i++)
                {
                    borderTilemap.SetTile(new Vector3Int(originX + i, originY - tilesPerUnit, 0), mapInfo.mapBorderRuletile);
                    if (direction == Direction.Up)
                    {
                        borderTilemap.SetTile(new Vector3Int(originX + i, originY - tilesPerUnit - 1, 0), mapInfo.mapBorderRuletile);
                        borderTilemap.SetTile(new Vector3Int(originX + i + 1, originY - tilesPerUnit, 0), mapInfo.mapBorderRuletile);
                        borderTilemap.SetTile(new Vector3Int(originX + i + 1, originY - tilesPerUnit - 1, 0), mapInfo.mapBorderRuletile);
                        borderTilemap.SetTile(new Vector3Int(originX + i - 1, originY - tilesPerUnit, 0), mapInfo.mapBorderRuletile);
                        borderTilemap.SetTile(new Vector3Int(originX + i - 1, originY - tilesPerUnit - 1, 0), mapInfo.mapBorderRuletile);
                    }
                    else if (direction == Direction.Down)
                    {
                        borderTilemap.SetTile(new Vector3Int(originX + i, originY - tilesPerUnit + 1, 0), mapInfo.mapBorderRuletile);
                        
                    }
                }
            }
        }
        private void PlaceNoRoomBlock(int x, int y)
        {
            for (int lx = x * tilesPerUnit; lx < (x * tilesPerUnit) + tilesPerUnit; lx++)
            {
                for (int ly = y * tilesPerUnit; ly < (y * tilesPerUnit) + tilesPerUnit; ly++)
                {
                    noRoomTilemap.SetTile(new Vector3Int(lx, -ly - 1, 0), mapInfo.noRoomRuletile);
                }
            }
        }
        private void PlaceRoomDecorationBackground(int x, int y)
        {
            for (int lx = x * tilesPerUnit; lx < (x * tilesPerUnit) + tilesPerUnit; lx++)
            {
                for (int ly = y * tilesPerUnit; ly < (y * tilesPerUnit) + tilesPerUnit; ly++)
                {
                    if (decorationPerlinNoise.GetNoise(lx, ly) < 0.5f)
                    {
                        inRoomDecorationTilemap.SetTile(new Vector3Int(lx, -ly - 1, 0), mapInfo.roomDecorationRuletile);
                    }
                }
            }
        }
        private int GetBottomRoomIndex()
        {
            for (int y = mapInfo.MatrixMapSizeY - 1; y >= 0; y--)
            {
                for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
                {
                    if (mapGenerator.MapMatrix[x, y] != null)
                    {
                        return y;
                    }
                }
            }
            return mapInfo.MatrixMapSizeY;
        }
        private async Awaitable CreateRooms()
        {
            // Instanciar las habitaciones en el mundo
            foreach (RoomNode roomNode in roomsNodes)
            {
                if (roomNode.RoomInfo.roomPrefab != null)
                {
                    //Instaciamos el prefab de la sala
                    GameObject roomGO = Instantiate(
                        roomNode.RoomInfo.roomPrefab, 
                        new Vector3(roomNode.GridPos.x * tilesPerUnit, roomNode.GridPos.y * -tilesPerUnit, 0)+transform.position,
                        Quaternion.identity,
                        mapRoomsParent.transform
                    );
                    roomGO.name += "x"+ roomNode.GridPos.x + ",y" + roomNode.GridPos.y;
                    // recogemos el RoomInstance
                    RoomInstance roomInstance = roomGO.GetComponent<RoomInstance>();
                    roomsInstances.Add(roomInstance);
                    roomNode.roomInstatiated = roomInstance;
                    roomInstance.SetRoomSize(roomNode.RoomInfo.grid.width, roomNode.RoomInfo.grid.height);
                    roomInstance.MakeDoors(roomNode.ConectedDoors);
                    roomInstance.PlaceEnemies(mapEnemiesParent, roomNode.EnemiesInRoom);
                    roomInstance.PlaceCrates(mapCratesParent, roomNode.CratesInRoom);
                    roomInstance.PlaceCandles(mapCandleParent, roomNode.CandlesInRoom);
                    roomInstance.PlaceCheckpoint(mapExtraEnviormentParent, roomNode.Checkpoint);
                    roomInstance.PlaceChest(mapExtraEnviormentParent, roomNode.Chest);
                    roomInstance.ClearSpawnPoints();
                }
            }
        }
        private async Awaitable SetRinjin()
        {
            for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
            {
                for (int y = 0; y < mapInfo.MatrixMapSizeY; y++)
                {
                    if (mapGenerator.MapMatrix[x, y] != null)
                    {
                        for (int lx = x - 1; lx < x + 2; lx++)
                        {
                            for (int ly = y - 1; ly < y + 2; ly++)
                            {
                                if (
                                    mapGenerator.IsInsideMap(lx, ly)
                                    && mapGenerator.MapMatrix[lx, ly] != null
                                    && mapGenerator.MapMatrix[lx, ly] != mapGenerator.MapMatrix[x, y]
                                    && !mapGenerator.MapMatrix[x, y].roomInstatiated.Rinjin.Contains(mapGenerator.MapMatrix[lx, ly].roomInstatiated)
                                    )
                                {
                                    mapGenerator.MapMatrix[x, y].roomInstatiated.Rinjin.Add(mapGenerator.MapMatrix[lx, ly].roomInstatiated);
                                }
                            }
                        }
                    }
                }
            }
        }
        private void DebugMap()
        {
            for (int y = 0; y < mapInfo.MatrixMapSizeY; y++)
            {
                string str = "";

                for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
                {
                    RoomNode ri = mapGenerator.MapMatrix[x, y];

                    if (ri != null)
                    {
                        str += " [#]";
                    }
                    else
                    {
                        str += " [0]";
                    }
                }
                Debug.Log(str);
            }
            Debug.Log("Rooms: " + mapGenerator.CurrentRooms);
        }
        public void GenMap()
        {
            //PrepareGeneration();
            mapGenerator.Seed = seed;
            mapGenerator.GenerateMap();
            InstantiateMap();
            if (isVerbose)
            {
                DebugMap();
                Debug.Log("Map generated with seed: " + seed);
            }
            //UnloadRooms();
            RoomInstance.currentLoaded.AddRange(roomsInstances);
            //RoomInstance.roomsWithPlayer.Add(mapGenerator.startRoom.roomInstatiated);

        }
    }
}
