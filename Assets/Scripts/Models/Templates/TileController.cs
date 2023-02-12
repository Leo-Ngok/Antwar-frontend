using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Models
{
    public class TileController : BaseController
    {
        public const int MAX_SIZE = 31;
        public const int Edges = 6;
        public const float maxPh = 100f;
        public GameController gameController;
        public TownHallController townHallController0, townHallController1;
        // 0 is empty, 1 is tower, 2 is barrack, 3 is townHall
        public enum BuildingType
        {
            empty, tower, barrack, townHall
        }
        
        public static BaseController[,] BuildingTypeStore = new BaseController[MAX_SIZE, MAX_SIZE];

        /// <summary>
        /// params: [ playerID, x, y, direction ]
        /// </summary>
        public static float[,,,] Pheromones = new float[2, MAX_SIZE, MAX_SIZE, Edges];
        
        public static void StoreBuilding(Point point, BaseController type)
        {
            BuildingTypeStore[point.x, point.y] = type;
        }

        public static void DeleteBuilding(Point point)
        {
            BuildingTypeStore[point.x, point.y] = null;
        }

        public static BaseController GetBuildingTypeByTpos(Point tpos)
        {
            return BuildingTypeStore[tpos.x, tpos.y];
        }
        
        void Start()
        {
            tilemap = GetComponent<Tilemap>();
            StoreBuilding(gameController.TownHall0absPos, townHallController0);
            StoreBuilding(gameController.TownHall1absPos, townHallController1);
        }
        void Update()
        {
        }
    }
}

