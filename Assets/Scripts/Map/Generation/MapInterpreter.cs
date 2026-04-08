using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class MapInterpreter : MonoBehaviour
    {
        MapGenerator mapGenerator;
        [SerializeField] private SO_MapInfo mapInfo;

        private GameObject mapParent;

        [SerializeField] private int seed = 0;

        [SerializeField] private InputActionReference _generateLastSeed;
        [SerializeField] private InputActionReference _generateRandomSeed;
        [SerializeField] private InputActionReference _generateMap;

        private List<RoomInstance> roomInstances;

        private void Awake()
        {
            _generateLastSeed.action.performed += GenerateLastSeedInput;
            _generateRandomSeed.action.performed += GenerateRandomSeedInput;
            _generateMap.action.performed += GenerateMapInput;
        }
        private void Start()
        {
            mapGenerator = new MapGenerator(mapInfo, seed);
            mapGenerator.GenerateMap();
            Debug.Log("Seed: " + seed);
        }

        private void InstantiateMap()
        {
            // Destruir el mapa anterior si existe
            if (mapParent != null)
            {
                Destroy(mapParent);
            }
            mapParent = new GameObject("Map");

            roomInstances = new();
            // Recojer las instancias de habitaciones del mapa generado
            for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
            {
                for (int y = 0; y < mapInfo.MatrixMapSizeY; y++)
                {
                    if (mapGenerator.MapMatrix[x, y] != null && !roomInstances.Contains(mapGenerator.MapMatrix[x, y]))
                    {
                        roomInstances.Add(mapGenerator.MapMatrix[x, y]);
                    }
                }
            }
            // Instanciar las habitaciones en el mundo
            foreach (RoomInstance roomInstance in roomInstances)
            {
                Instantiate(
                    roomInstance.RoomInfo.roomPrefab,
                    new Vector3(roomInstance.GridPos.x * 10, 0, roomInstance.GridPos.y * 10), 
                    Quaternion.identity, 
                    mapParent.transform);
            }

        }

        private void DebugMap()
        {
            for (int y = 0; y < mapInfo.MatrixMapSizeY; y++) 
            {
                string str = "";

                for (int x = 0; x < mapInfo.MatrixMapSizeX; x++)
                {
                    RoomInstance ri = mapGenerator.MapMatrix[x, y];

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
        private void GenerateMapInput(InputAction.CallbackContext context)
        {
            Debug.Log("Generating map");
            //InstantiateMap();
            DebugMap();
        }
        private void GenerateRandomSeedInput(InputAction.CallbackContext context)
        {
            seed = (int)DateTime.Now.Ticks;
            mapGenerator.changeSeed(seed);
            mapGenerator.GenerateMap();
        }

        private void GenerateLastSeedInput(InputAction.CallbackContext context)
        {
            mapGenerator.changeSeed(seed);
            mapGenerator.GenerateMap();
        }
        private void OnDestroy()
        {
            _generateLastSeed.action.performed -= GenerateLastSeedInput;
            _generateRandomSeed.action.performed -= GenerateRandomSeedInput;
            _generateMap.action.performed -= GenerateMapInput;
        }
    }
}
