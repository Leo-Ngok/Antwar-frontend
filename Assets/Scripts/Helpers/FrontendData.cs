using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace Helper
{
    /// <summary>
    /// Data packet for interaction to HTML frontend.
    /// </summary>
    [Serializable]
    public class FrontendData
    {
        /// <summary>
        /// message type for communication between frontend 
        /// and the player. 
        /// </summary>
        /// <see href="link">https://docs.saiblo.net/developer/developer.html#_14 </see>
        public enum MsgType
        {
            init_player_player,
            init_replay_player,
            init_spectator_player,
            load_frame,
            load_prev_frame,
            load_next_frame
        }
        [JsonConverter(typeof(StringEnumConverter))]
        public MsgType message { get; set; }
        public string payload { get; set; }
        public string token { get; set; }
        public List<RenderDatum> replay_data { get; set; }
    }
}

