using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SR_MXM
{
    public class RoomInstance : MonoBehaviour
    {

        [SerializeField] private Tilemap RoomWallsTilemap;
        [SerializeField] private RuleTile RoomRuleTile;
        [SerializeField] private List<RoomDoorBehaviour> RoomDoorsBehaviours;
        [SerializeField] private List<Transform> EnemiesSpawnpoints;
        [SerializeField] private List<RoomTrapBehaviour> RoomTrapsBehaviours;
        private void Awake()
        {
            if (RoomWallsTilemap == null) Debug.LogError("RoomWallsTilemap is NULL");
            if (RoomRuleTile == null) Debug.LogError("RoomRuleTile is NULL");
        }

        public void MakeDoors(List<DoorInfo> connectedDoors)
        {
            //Debug.Log("Making doors for room " + gameObject.name);
            //Debug.Log("Connected doors: " + connectedDoors.Count);
            //Debug.Log("Room doors: " + RoomDoorsBehaviours.Count);

            foreach (RoomDoorBehaviour doorBehaviour in RoomDoorsBehaviours)
            {
                bool doorConnected = false;
                foreach (DoorInfo cDoor in connectedDoors)
                {
                    Debug.Log("Comparing door " + doorBehaviour.DoorInfo.position + " with connected door " + cDoor.position);
                    if (doorBehaviour.DoorInfo.Equals(cDoor))
                    {
                        doorConnected = true;
                        createDoorHole(doorBehaviour.DoorInfo);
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


    }
    [Serializable]
    public struct RoomDoorBehaviour
    {
        //info de la puerta -> direccion y posicion
        public DoorInfo DoorInfo;
        // GameObject Padre de el camino que se crea cuando cuando la puerta esta abierta
        public GameObject DoorWay;
    }
    [Serializable]
    public struct RoomTrapBehaviour
    {
        public GameObject TrapGameObject;
        public GameObject TrapWay;
    }
}