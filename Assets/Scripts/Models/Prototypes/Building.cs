
using System;

namespace Models
{
    [Serializable]
    public class Building : Base
    {
        /// <summary>
        /// Behavior of the building in the last frame.
        /// Play corresponding animation in its controller.
        /// </summary>
        public enum Behavior
        {
            Deploy = -1, Demolish = 0, Nil = 1
        }
        public Behavior Type { get; set; }

        public int attack;
        public int attackPower;
    }
}

