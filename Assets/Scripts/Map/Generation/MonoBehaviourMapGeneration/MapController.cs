using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

namespace SR_MXM
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private bool isVerbose;
        [SerializeField] private bool generateInStart;

        [SerializeField] private int seed = 0;

        private MapGenerator mapGenerator;
        [SerializeField] private SO_MapInfo mapInfo;
        private DecorationPerlinNoise decorationPerlinNoise;

        private GameObject mapRoomsParent;
        private GameObject mapEnviormentParent;

        [SerializeField] private RuleTile noRoomRuletile;
        [SerializeField] private RuleTile roomDecorationRuletile;
        [SerializeField] private RuleTile mapBorderRuletile;
        [SerializeField] private Tilemap noRoomTilemap;
        [SerializeField] private Tilemap inRoomDecorationTilemap;

        public readonly int tilesPerUnit = 10;
        private List<RoomNode> roomsNodes;
        private List<RoomInstance> roomsInstances;

        [SerializeField] private InputActionReference _generateMapRandom;
        [SerializeField] private InputActionReference _generateMapSeed;

        private void Awake()
        {
            _generateMapRandom.action.performed += GenerateMapInputRandom;
            _generateMapSeed.action.performed += GenerateMapInputSeed;

            seed = (int)DateTime.Now.Ticks;
            mapGenerator = new MapGenerator(mapInfo, seed);
            decorationPerlinNoise = new DecorationPerlinNoise(mapInfo.MatrixMapSizeX, mapInfo.MatrixMapSizeY);
            decorationPerlinNoise.StartGeneration(seed/100);
            if (isVerbose) Debug.Log("Seed: " + seed);

        }
        private void Start()
        {
            if (noRoomTilemap == null) Debug.LogError("noRoomsTilemap is NULL");
            if (noRoomRuletile == null) Debug.LogError("RoomRuletile is NULL");
            
            if (generateInStart) GenMap();
        }

        private void InstantiateMap()
        {
            // Destruir el mapa anterior si existe
            if (mapRoomsParent != null) Destroy(mapRoomsParent);
            if (mapEnviormentParent != null) Destroy(mapEnviormentParent);

            mapRoomsParent = new GameObject("Map");
            mapEnviormentParent = new GameObject("Environment");

            InterpretateMap();

            CreateRooms();

            CreateMapBorders();

            SetRinjin();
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

        private void InterpretateMap()
        {
            // Limpiar mapa y refs
            roomsNodes = new();
            roomsInstances = new();
            noRoomTilemap.ClearAllTiles();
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
                    }
                }
            }
        }
        private void CreateMapBorders()
        {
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
                    noRoomTilemap.SetTile(new Vector3Int(originX, originY - i, 0), mapBorderRuletile);
                }
            }
            else
            {
                for (int i = 0; i < tilesPerUnit; i++)
                {
                    noRoomTilemap.SetTile(new Vector3Int(originX + i, originY - tilesPerUnit, 0), mapBorderRuletile);
                }
            }
        }

        private void PlaceNoRoomBlock(int x, int y)
        {
            for (int lx = x * tilesPerUnit; lx < (x * tilesPerUnit) + tilesPerUnit; lx++)
            {
                for (int ly = y * tilesPerUnit; ly < (y * tilesPerUnit) + tilesPerUnit; ly++)
                {
                    noRoomTilemap.SetTile(new Vector3Int(lx, -ly - 1, 0), noRoomRuletile);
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
                        inRoomDecorationTilemap.SetTile(new Vector3Int(lx, -ly - 1, 0), roomDecorationRuletile);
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
        private void CreateRooms()
        {
            // Instanciar las habitaciones en el mundo
            foreach (RoomNode roomNode in roomsNodes)
            {
                if (roomNode.RoomInfo.roomPrefab != null)
                {
                    //Instaciamos el prefab de la sala
                    GameObject roomGO = Instantiate(
                        roomNode.RoomInfo.roomPrefab,
                        new Vector3(roomNode.GridPos.x * tilesPerUnit, roomNode.GridPos.y * -tilesPerUnit, 0),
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
                    roomInstance.PlaceObjects(mapEnviormentParent, roomNode.EnemiesInRoom, roomNode.CratesInRoom, roomNode.CandlesInRoom, roomNode.Chest, roomNode.Checkpoint);
                    
                }
            }
        }
        private void SetRinjin()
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
        private void GenMap()
        {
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
        private void GenerateMapInputRandom(InputAction.CallbackContext context)
        {
            seed = (int)DateTime.Now.Ticks;
            GenMap();
        }
        private void GenerateMapInputSeed(InputAction.CallbackContext context)
        {
            GenMap();
        }
        private void OnDestroy()
        {
            _generateMapRandom.action.performed -= GenerateMapInputRandom;
            _generateMapSeed.action.performed -= GenerateMapInputSeed;
        }
    }
}
