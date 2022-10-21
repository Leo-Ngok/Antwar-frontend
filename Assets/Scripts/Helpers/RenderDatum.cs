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
        public List<Building> Camps { get; set; }
        public List<Building> Towers { get; set; }
        public int Coins { get; set; }
        /// <summary>
        /// Time in milliseconds elapsed since
        /// Jan-1, 1970
        /// </summary>
        public int TimeStamp { get; set; }
        // TODO: define more fields for pratical usages.
        public RenderDatum()
        {
            ants = new List<Ant>();
            Camps = new List<Building>();
            Towers = new List<Building>();

        }
    }
    /// <summary>
    /// The abstract point defined.
    /// </summary>
    [Serializable]
    public class Point
    {
        public int x { get; set; }
        public int y { get; set; }
    }
}

