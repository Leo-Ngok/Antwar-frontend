using Models;
using System;
using System.Collections.Generic;

namespace Helper
{
    /// <summary>
    /// Data packet sent from Judger.
    /// Represent a frame of scene.
    /// </summary>
    [Serializable]
    public class RenderDatum
    {
        public List<Ant> ants { get; set; }
        public List<Building> barracks { get; set; } // rename the field to barracks
        public List<Building> towers { get; set; }
        public List<Bullet> attacks { get; set; }
        public List<int> camps { get; set; } // rename the field to camps
        public List<int> coins { get; set; }
        [Obsolete]
        public int Coins { get; set; }

        public List<List<List<List<dynamic>>>> pheromone { get; set; }
        /// <summary>
        /// Time in milliseconds elapsed since
        /// Jan-1, 1970
        /// </summary>
        public int TimeStamp { get; set; }

        public int winner { get; set; }
        public string message { get; set; }
        [Obsolete]
        public string messgae { get; set; }
        // TODO: define more fields for practical usages.
        public RenderDatum()
        {
            ants = new List<Ant>();
            barracks = new List<Building>();
            towers = new List<Building>();
            attacks = new List<Bullet>();
            pheromone = new List<List<List<List<dynamic>>>>();
        }
    }
    /// <summary>
    /// The abstract point defined.
    /// </summary>
    [Serializable]
    public class Point
    {
        public Point() { }
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int x { get; set; }
        public int y { get; set; }

        const int DimX = 30;
        const int DimY = 30;
        public void Invert()
        {
            x = DimX - x - (1 - y % 2);
            y = DimY - y;
        }
    }
}

