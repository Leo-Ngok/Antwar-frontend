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
            load_next_frame,
            load_players,
            save_result
        }
        [JsonConverter(typeof(StringEnumConverter))]
        public MsgType message { get; set; }
        public string payload { get; set; }
        public string token { get; set; }
        public List<ReplayEntry> replay_data { get; set; }
        public int index { get; set; }
    }
    public class FrontendReplyData
    {
        public enum MsgType
        {
            init_successfully,
            initialize_result,
            resized,
            game_record,
            error_marker,
            loaded
        }
        [JsonConverter(typeof(StringEnumConverter))]
        public MsgType message { get; set; }
        public int number_of_frames { get; set; }
        public int height { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public GameStatus game_status { get; set; }
        public bool init_result { get; set; }
        public string game_record { get; set; }
        public string err_msg { get; set; }
    }
}

