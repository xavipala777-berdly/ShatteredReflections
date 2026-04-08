using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public class MapGenerator
    {
        // ScriptableObject con la información del mapa que no varia entre ejecuciones, como el tamaño del mapa, las salas posibles, la sala de inicio y la sala de fin

        private SO_MapInfo mapInfo;
        private DifficultyPerlinNoise difficultyPerlinNoise;

        // Semilla para la generación aleatoria del mapa, necesaria para que la generación sea reproducible, se puede cambiar para generar un mapa diferente con la misma información
        public int Seed {get; private set; }

        // Matriz que representa el mapa, cada posicion puede ser null o contener una referencia a una instancia de sala
        public RoomInstance[,] MapMatrix { get; private set; }

        // Numero de salas actualmente colocadas en el mapa, necesario para saber cuando colocar la sala de fin y para limitar el numero de salas colocadas al numero deseado
        public int CurrentRooms { get; private set; }

        // Numero de salas hostiles colocadas seguidas, necesario para limitar el numero de salas hostiles seguidas y asi evitar mapas con muchas salas hostiles seguidas que pueden ser muy dificiles
        private int ActualHostileRoomsStreak;

        // Random necesario para la generación aleatoria del mapa, se inicializa con la semilla dada para que la generación sea reproducible
        private System.Random rng;

        private int maxRoomPlaceTrys = 10;
        private int recursionDepth = 0;
        private int maxRecursionDepth = 200;

        public MapGenerator(SO_MapInfo mapInfo, int seed)
        {
            this.mapInfo = mapInfo;
            this.Seed = seed;
        }

        public void changeSeed(int newSeed)
        {
            Seed = newSeed;
        }

        public void GenerateMap()
        {
            rng = new System.Random(Seed);

            CurrentRooms = 0;
            MapMatrix = new RoomInstance[mapInfo.MatrixMapSizeX, mapInfo.MatrixMapSizeY];
            RoomInstance startRoom = PlaceStartRoom();
            PlaceNormalRooms(startRoom);
        }

        private RoomInstance PlaceStartRoom()
        {
            Vector2Int center = new Vector2Int(mapInfo.MatrixMapSizeX / 2, mapInfo.MatrixMapSizeY / 2);
            int width = mapInfo.StartRoom.grid.width;
            int height = mapInfo.StartRoom.grid.height;
            Vector2Int origin = center - new Vector2Int(width / 2, height / 2);

            RoomInstance startRoomInstance = new RoomInstance
            {
                GridPos = origin,
                Difficulty = 0,
                RoomInfo = mapInfo.StartRoom
            };

            startRoomInstance.ConectedDoors.Add(startRoomInstance.RoomInfo.doors[0]);
            for (int y = origin.y; y < startRoomInstance.RoomInfo.grid.height + origin.y; y++)
            {
                for (int x = origin.x; x < startRoomInstance.RoomInfo.grid.width + origin.x; x++)
                {
                    if (IsInsideMap(x, y) && mapInfo.StartRoom.grid.Get(x - origin.x, y - origin.y))
                    {
                        MapMatrix[x, y] = startRoomInstance;
                    }
                }
            }
            return startRoomInstance;
        }

        private void PlaceNormalRooms(RoomInstance startRoomInstance)
        {
            DoorInfo startDoor = startRoomInstance.ConectedDoors[0];
            Vector2Int startDoorWorldPos = startRoomInstance.GridPos + startDoor.position;
            PlaceRoom(startDoorWorldPos, startDoor.direction);
        }

        // Método recursivo que intenta colocar una sala conectada a la sala anterior
        // si se consigue colocar la sala se vuelve a llamar al método para intentar colocar otra sala conectada a esta nueva sala
        // y así sucesivamente hasta colocar el numero de salas deseado o no poder colocar mas salas
        // El método retorna un booleano que indica si se ha podido colocar la sala o no
        // necesario para el método recursivo para saber si se ha podido colocar una sala conectada a la sala actual y así intentar colocar otra sala conectada a esta nueva sala

        private bool PlaceRoom(Vector2Int previousPosition, Direction comingDirection)
        {
            // TODO Implemetar sistema de Dificultad
            Debug.Log("Depth: " + recursionDepth + " Rooms: " + CurrentRooms);
            recursionDepth++;
            if (recursionDepth > maxRecursionDepth)
            {
                recursionDepth--;
                return false;
            }


            bool placingEndRoom = CurrentRooms >= mapInfo.Rooms;

            // TODO: Implementar lógica para seguir desde una sala existente en caso de llegar a una sala ya colocada, no solo retornar false

            //Scriptable object de la sala que se intenta colocar
            SO_RoomInfo nextRoomInfo;

            // lista de puertas que puedo conectarme desde la que vengo a la que se intenta colocar
            List<DoorInfo> conectableDoors;

            //puerta a la que voy a intentar conectarme
            DoorInfo doorToConect;

            // Punto de la matriz desde el que se tiene que empezar a comprovar si puedo colocar la sala
            // Siempre situado arriba a la derecha de la sala que quiero colocar
            Vector2Int comprovationOrigin;
            
            // Booleano que indica si he podido co0locar la sala que he querido poner
            bool canPlace = true;

            // Numero de intentos de colocación de sala (1 por sala)
            int trys = 0;

            // DO-WHILE que intanta colocar una sala, si dicha sala no se puede colocar intenta con otra distinta hasta llegar a un numero maximo de intentos
            // si se llega a dicho numero sin poder colocar ninguna sala se retorna false
            do
            {
                trys++;

                // DO-WHILE que elige una sala y comprueba si tiene alguna puerta que pueda conectarse a la dirección desde la que vengo
                // si no tiene ninguna puerta conectable se vuelve a elegir otra sala hasta encontrar una con al menos una puerta conectable
                do
                {
                    conectableDoors = new();
                    // Elijo una sala aleatoria de las posibles, si estoy intentando colocar la sala de fin elijo la sala de fin directamente
                    nextRoomInfo = placingEndRoom ? mapInfo.EndRoom : RandRoom();
                    // Compruebo que puertas de esa sala pueden conectarse a la dirección desde la que vengo
                    foreach (DoorInfo door in nextRoomInfo.doors)
                    {
                        if (door.direction.Opposite() == comingDirection)
                        {
                            conectableDoors.Add(door);
                        }
                    }
                } while (conectableDoors.Count == 0 && !placingEndRoom);
                if (conectableDoors.Count == 0 && placingEndRoom)
                {
                    recursionDepth--;
                    return false;
                }
                // Elijo aleatoriamente una de las puertas conectables
                // No es necesario un if(!=null) porque el bucle anterior garantiza que la lista de puertas conectables no esta vacia
                doorToConect = RandDoor(conectableDoors);

                // Calcular la posición de la nueva sala en base a la posición de la sala anterior, la dirección de conexión y la posición de la puerta a conectar
                comprovationOrigin =
                    previousPosition
                    + comingDirection.ToVector2Int()
                    - doorToConect.position;

                // Comprobar si se puede colocar la sala en esa posición, comprobando que todas las posiciones de la matriz que ocuparía la sala están vacías y dentro del mapa
                canPlace = true;
                for (int y = comprovationOrigin.y; y < nextRoomInfo.grid.height + comprovationOrigin.y; y++)
                {
                    for (int x = comprovationOrigin.x; x < nextRoomInfo.grid.width + comprovationOrigin.x; x++)
                    {
                        // Si la posición esta dentro del mapa
                        if (IsInsideMap(x, y)) 
                        {
                            // Si la posición esta ocupada por otra sala y la sala que quiero colocar ocupa esa posición, no se puede colocar la sala
                            if (nextRoomInfo.grid.Get(x - comprovationOrigin.x, y - comprovationOrigin.y) && MapMatrix[x, y] != null) 
                            {
                                canPlace = false;
                                break;
                            }
                        }
                        // Si la posición esta fuera del mapa no se puede colocar la sala
                        else
                        {
                            canPlace = false;
                            break;
                        }
                    }
                    if (!canPlace) break;
                }
                // Si la sala se ha podido colocar se sale del bucle, si no se ha podido colocar se vuelve a intentar con otra sala hasta llegar al numero maximo de intentos
            } while (!canPlace && trys < maxRoomPlaceTrys);

            // Si no se ha podido colocar ninguna sala se retorna false
            if (!canPlace)
            {
                recursionDepth--;
                return false;
            }

            // Creamos la instancia de la sala y le asignamos la puerta conectada
            RoomInstance newRoomInstance = new RoomInstance
            {
                GridPos = comprovationOrigin,
                //Difficulty = HostileRoomsStreak > 0 ? HostileRoomsStreak : 1,
                RoomInfo = nextRoomInfo
            };
            newRoomInstance.ConectedDoors.Add(doorToConect);

            // Colocamos la sala en el mapa actualizando la matriz con la referencia a la sala en las posiciones que ocupa dicha sala
            for (int y = comprovationOrigin.y; y < nextRoomInfo.grid.height + comprovationOrigin.y; y++)
            {
                for (int x = comprovationOrigin.x; x < nextRoomInfo.grid.width + comprovationOrigin.x; x++)
                {
                    if (nextRoomInfo.grid.Get(x - comprovationOrigin.x, y - comprovationOrigin.y))
                    {
                        MapMatrix[x, y] = newRoomInstance;
                    }
                }
            }

            CurrentRooms++;

            // Si la sala que se ha colocado es la sala de fin se retorna true para indicar que se ha acabado la generación del mapa
            if (placingEndRoom)
            {
                recursionDepth--;
                return true;
            }
            // ====================================================================
            // Apartir de aqui la sala de esta iteración esta colocada en la matriz
            // Y se decide por donde se va a intentar colocar la siguiente sala 
            // ====================================================================

            // Creo y relleno una lista de las puertas de la sala que acabo de colocar
            // Estas son las puertas por las que puedo seguir colocando salas, todas menos las puertas de direccion opuesta por la que he entrado
            // Excluyebdo la puerta por la que he entrado para evitar que intente vorlver hacia atrás
            List<DoorInfo> toContinueDoors = new();
            
            foreach (DoorInfo door in newRoomInstance.RoomInfo.doors)
            {
                if (door.direction != comingDirection.Opposite())
                {
                    toContinueDoors.Add(door);
                }
            }
            // ====================================================================
            // Llama a la funcion recursiva para intentar colocar una sala conectada a cada una de las puertas de la sala que acabo de colocar, hasta conseguir colocar una sala o agotar todas las puertas
            bool placed = false;
            while (toContinueDoors.Count > 0 && !placed)
            {
                DoorInfo nextPossibleDoor = RandDoor(toContinueDoors);
                toContinueDoors.Remove(nextPossibleDoor);
                placed = PlaceRoom(
                    newRoomInstance.GridPos + nextPossibleDoor.position,
                    nextPossibleDoor.direction
                    );
                if (placed) newRoomInstance.ConectedDoors.Add(nextPossibleDoor);
            }
            // ====================================================================
            // El bool que retorna la función recursiva es el que indica si se ha acabado la generación del mapa
            // Si una sala retorna true significa que la recursividad se acabará porque ya esta todo colocado
            if (placed) 
            {
                recursionDepth--;
                return true;
            } else
            {
                recursionDepth--;
                return false;
            }
        }

        private SO_RoomInfo RandRoom()
        {
            return mapInfo.PossibleRooms[rng.Next(0, mapInfo.PossibleRooms.Length)];
        }
        private DoorInfo RandDoor(List<DoorInfo> doors)
        {
            if (doors.Count == 0) return null;
            return doors[rng.Next(0, doors.Count)];
        }

        private bool IsInsideMap(int x, int y)
        {
            return (x >= 0 && y >= 0 && x < MapMatrix.GetLength(0) && y < MapMatrix.GetLength(1));
        }
    }
}