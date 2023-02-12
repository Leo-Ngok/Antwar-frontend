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
            TargetPointSet, // TargetPointSet - Set a target point for ants of your own
            FirstAntSet, // FirstAntSet - Set an ant of your opponent to be the focus of your towers
            TowerBuild, TowerUpgrade, TowerDestroy,
            BarrackBuild, BarrackDestroy,
            PutAnt, DeleteAnt, MaxCoin,
            Error
        }
        
        /// <summary>
        /// Identifier of the building.
        /// Null for deploy action.
        /// </summary>
        public int id { get; set; } = -1;
        /// <summary>
        /// A player can deploy, upgrade or demolish a building.
        /// </summary>
        // TODO: (Optional) Uncomment the line below if you need enum string to be put in JSON string.
        // [JsonConverter(typeof(StringEnumConverter))]
        public RequestType type { get; set; } = RequestType.Error;

        /// <summary>
        /// Position of attempt to deploy a building.
        /// </summary>
        public Point pos { get; set; } = new Point(-1, -1);

        public int args { get; set; } = -1;
    }
}

