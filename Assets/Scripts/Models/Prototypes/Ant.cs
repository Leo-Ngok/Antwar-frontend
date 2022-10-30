
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using UnityEngine;

namespace Models
{
    [Serializable]
    public class Ant : Base
    {
        //public int hp = 100;
        public float speed = 10;
        // TODO: Implement extra fields here for sake of convenience.
        public int move { get; set; }
        public enum State
        {
            alive, success, fail, too_old
        }
        [JsonConverter(typeof(StringEnumConverter))]
        public State status { get; set; }
    }
}

