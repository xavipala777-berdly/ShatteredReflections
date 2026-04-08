using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "SO_MapInfo", menuName = "Scriptable Objects/Map/Map Info")]
    // ScriptableObject con la información del mapa que no varia entre ejecuciones, como el tamaño del mapa, las salas posibles, la sala de inicio y la sala de fin
    // Al ser ScriptableObject, esta información se puede modificar desde el editor de Unity y se puede reutilizar en diferentes mapas sin tener que modificar el código
    public class SO_MapInfo: ScriptableObject
    {
        //Tamaño de la matriz del mapa, no tiene que ser necesariamente igual al número de salas, ya que puede haber espacios vacíos en la matriz
        public int MatrixMapSizeX;
        public int MatrixMapSizeY;

        //Número total de salas que se quieren colocar en el mapa, sin incluir la sala de inicio y la sala de fin
        public int Rooms;
        //Número máximo de salas hostiles que se pueden colocar en el mapa, sin incluir la sala de inicio y la sala de fin, y el número máximo de salas hostiles que se pueden colocar seguidas
        public int MaxHostileRooms;
        public int MaxHostileRoomsStreak;

        //Sala de inicio, salas posibles y sala de fin, estas son referencias a ScriptableObjects de tipo SO_RoomInfo, que contienen la información de cada sala, como el número de puertas, etc.
        public SO_RoomInfo StartRoom;
        public SO_RoomInfo[] PossibleRooms;
        public SO_RoomInfo EndRoom;
    }
}