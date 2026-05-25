using UnityEngine;
using UnityEngine.Rendering;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "SO_MapInfo", menuName = "Scriptable Objects/Map/Map Info")]
    // ScriptableObject con la información del mapa que no varia entre ejecuciones, como el tamaño del mapa, las salas posibles, la sala de inicio y la sala de fin
    // Al ser ScriptableObject, esta información se puede modificar desde el editor de Unity y se puede reutilizar en diferentes mapas sin tener que modificar el código
    public class SO_MapInfo: ScriptableObject
    {
        //Tamaño de la matriz del mapa
        public int MatrixMapSizeX;
        public int MatrixMapSizeY;

        //Número total de salas que se quieren colocar en el mapa, sin incluir la sala de inicio y la sala de fin
        public int Rooms;

        //Sala de inicio, siempre la misma por nivel
        public SO_RoomInfo StartRoom;

        // Lista de salas normal, las más comunes en el nivel
        public SO_RoomInfo[] PossibleNormalRooms;

        // Lista de salas de Miniboss
        public SO_RoomInfo[] PossibleMinibossRooms;

        //Sala final, siempre la misma por nivel
        public SO_RoomInfo EndRoom;

        //Listas de los diferentes prefabs que se usaran a la hora de poblar salas
        public GameObject[] PossibleEnemiesPrefabs;
        public GameObject[] PossibleCratesStructurePrefabs;
        public GameObject[] PossibleCandlesPrefabs;
        public GameObject[] PossibleChestPrefabs;
        public GameObject[] PossibleCheckpointPrefabs;

        public ItemData[] PossibleItems;

        public RuleTile noRoomRuletile;
        public RuleTile roomDecorationRuletile;
        public RuleTile mapBorderRuletile;

        public int roomsBetweenCheckpoints;
        
        public int minEnemiesPerRoom;

        public int maxItemsChest;
        public int minItemsChest;

        public int itemInCratesSpawnRate;
        public int midBranchChestSpawnRate;

    }
}