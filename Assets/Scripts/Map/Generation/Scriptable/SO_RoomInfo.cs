using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "SO_RoomInfo", menuName = "Scriptable Objects/Map/Room")]
    // ScriptableObject con la información de cada sala que no varia, como el número de puertas, etc.
    public class SO_RoomInfo : ScriptableObject
    {
        // Prefab de la sala, este prefab debe tener un componente de tipo RoomInterpreter, que es el que se encarga de instanciar las puertas y demás elementos de la sala
        // Se da por sentado que el prefab de la sala tiene un tamaño de 10x10 unidades
        public GameObject roomPrefab;

        // Tipo de sala, puede ser de inicio, normal o de jefe, esto se puede usar para diferenciar el comportamiento de cada tipo de sala, por ejemplo, para colocar enemigos más fuertes en las salas de jefe
        public RoomType roomType;
        public string DebugLetter;
        // Array de puertas de la sala, cada puerta tiene una dirección y una posición relativa a la sala
        public DoorInfo[] doors;

        // Grid de la sala que define el layout de la sala, identifica la forma de la sala a la hora de colocarla en el mapa
        public BoolGrid grid;

        // Método que se llama cada vez que se modifica el ScriptableObject en el editor, para seajustar el tamaño del grid al tamaño de la sala
        private void OnValidate()
        {
            if (grid != null) grid.Init();
        }
    }
}