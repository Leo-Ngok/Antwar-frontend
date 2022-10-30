using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace Helper
{
    /// <summary>
    /// Data packet sent to Judger.
    /// </summary>
    [Serializable]
    public class ActionRequest
    {

        public enum RequestType
        {
            Deploy, Upgrade, Demolish
        }
        public enum BuildingType
        {
             None, Defense, Barrack
        }
        
        /// <summary>
        /// Identifier of the building.
        /// Null for deploy action.
        /// </summary>
        public int? id { get; set; }
        /// <summary>
        /// A player can deploy, upgrade or demolish a building.
        /// </summary>
        // TODO: (Optional) Uncomment the line below if you need enum string to be put in JSON string.
        // [JsonConverter(typeof(StringEnumConverter))]
        public RequestType Request { get; set; }
        /// <summary>
        /// Defense tower or barrack, depending on the key player pressed.
        /// </summary>
        // TODO: (Optional) Uncomment the line below if you need enum string to be put in JSON string.
        // [JsonConverter(typeof(StringEnumConverter))]
        public BuildingType type { get; set; }
        /// <summary>
        /// Whether the player wants to deploy an ant.
        /// When enabled, property Building is not applicable.
        /// </summary>
        public bool DeployAnt { get; set; }
        /// <summary>
        /// Position of attempt to deploy a building.
        /// </summary>
        public Point pos { get; set; }

        public int args { get; set; }
    }
}

