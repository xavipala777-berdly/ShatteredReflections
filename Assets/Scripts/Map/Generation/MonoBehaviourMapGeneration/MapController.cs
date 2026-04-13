using NUnit.Framework.Internal.Filters;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace SR_MXM
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] private bool isVerbose;

        [SerializeField] private int seed = 0;

        private MapGenerator mapGenerator;
        [SerializeField] private SO_MapInfo mapInfo;

        private GameObject mapRoomsParent;


        [SerializeField] private RuleTile noRoomRuletile;
        [SerializeField] private Tilemap noRoomTilemap;

        private List<RoomNode> roomsNodes;
        private List<RoomInstance> roomsInstances;

        [SerializeField] private InputActionReference _generateMap;

        private void Awake()
        {
            _generateMap.action.performed += GenerateMapInput;
        }
        private void Start()
        {
            if (noRoomTilemap == null) Debug.LogError("noRoomsTilemap is NULL");
            if (noRoomRuletile == null) Debug.LogError("RoomRuletile is NULL");

            mapGenerator = new MapGenerator(mapInfo, seed);
            Debug.Log("Seed: " + seed);
            ReGenMap();
        }

        private void InstantiateMap()
        {
            // Destruir el mapa anterior si existe
            if (mapRoomsParent != null)
            {
                Destroy(mapRoomsParent);
            }

            mapRoomsParent = new GameObject("Map");

            roomsNodes = new();
            roomsInstances = new();
            noRoomTilemap.ClearAllTiles();

            // Recojer las instancias de habitaciones del mapa generado
            for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
            {
                for (int y = 0; y < mapInfo.MatrixMapSizeY; y++)
                {
                    if (mapGenerator.MapMatrix[x, y] != null && !roomsNodes.Contains(mapGenerator.MapMatrix[x, y]))
                    {
                        roomsNodes.Add(mapGenerator.MapMatrix[x, y]);
                    }
                    else if (mapGenerator.MapMatrix[x,y] == null)
                    {
                        noRoomTilemap.SetTile(new Vector3Int(x, -y-1, 0), noRoomRuletile);
                    }
                }
            }
            for (int x = -1; x < mapInfo.MatrixMapSizeX+1; x++)
            {
                for (int y = 0; y < mapInfo.MatrixMapSizeY+2; y++)
                {
                    if (x == -1 || y == 0 || x == mapInfo.MatrixMapSizeX || y == mapInfo.MatrixMapSizeY+1)
                    {
                        noRoomTilemap.SetTile(new Vector3Int(x, -y, 0), noRoomRuletile);
                    }
                }
            }
            // Instanciar las habitaciones en el mundo
            foreach (RoomNode roomNode in roomsNodes)
            {
                if (roomNode.RoomInfo.roomPrefab != null)
                {
                    //Instaciamos el prefab de la sala
                    GameObject roomGO = Instantiate(
                        roomNode.RoomInfo.roomPrefab,
                        new Vector3(roomNode.GridPos.x * 10, roomNode.GridPos.y * -10, 0),
                        Quaternion.identity,
                        mapRoomsParent.transform
                    );
                    // recogemos el RoomInstance
                    RoomInstance roomInstance = roomGO.GetComponent<RoomInstance>();
                    roomsInstances.Add(roomInstance);
                    roomInstance.MakeDoors(roomNode.ConectedDoors);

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
                        str += " [" + ri.RoomInfo.DebugLetter + "]";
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
        private void ReGenMap()
        {
            seed = (int)DateTime.Now.Ticks;
            mapGenerator.Seed = seed;
            mapGenerator.GenerateMap();
            InstantiateMap();
        }

        private void GenerateMapInput(InputAction.CallbackContext context)
        {
            if (isVerbose) Debug.Log("Generating map...");
            ReGenMap();
            if (isVerbose)
            {
                DebugMap();
                Debug.Log("Map generated with seed: " + seed);
            }
        }

        private void OnDestroy()
        { 
            _generateMap.action.performed -= GenerateMapInput;
        }
    }
}
