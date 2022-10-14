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
        public List<Ant> Ants { get; set; }
        public List<Building> Camps { get; set; }
        public List<Building> Towers { get; set; }
        public int Coins { get; set; }
        /// <summary>
        /// Time in milliseconds elapsed since
        /// Jan-1, 1970
        /// </summary>
        public int TimeStamp { get; set; }
        // TODO: define more fields for pratical usages.
    }
    /// <summary>
    /// The abstract point defined.
    /// </summary>
    [Serializable]
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
}

