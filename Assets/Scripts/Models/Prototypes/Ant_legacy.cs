
using System;
using UnityEngine;

namespace Models
{
    [Serializable]
    public class Ant : Base
    {
        public int hp = 100;
        public float speed = 10;
        // TODO: Implement extra fields here for sake of convenience.
        public int move { get; set; }
    }
}

