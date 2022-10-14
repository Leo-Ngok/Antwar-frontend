using Helper;
using System;

namespace Models
{
    [Serializable]
    public class Base
    {
        /// <summary>
        /// Unique identifier of the GameObject
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// Abstract coordinate of GameObject
        /// </summary>
        public Point Position { get; set; }
        /// <summary>
        /// Owner the GameObject.
        /// </summary>
        public string Player { get; set; }
        /// <summary>
        /// CURRENT hitpoint of GameObject,
        /// *** not maximum hitpoint (we don't care about maximum). ***
        /// </summary>
        public int Hitpoint { get; set; }
    }
}

