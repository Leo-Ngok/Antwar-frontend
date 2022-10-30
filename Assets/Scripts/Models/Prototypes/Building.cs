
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
            Deploy = 0, Demolish = -1, Nil = 1
        }
        public Behavior Type { get; set; }

        public int attack;
        public int attackPower;
    }

    public class Bullet
    {
        /// <summary>
        /// Player ID of owner of Tower
        /// </summary>
        public int player { get; set; }
        /// <summary>
        /// ID of defense tower
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// ID of ant being attacked
        /// </summary>
        public int attack { get; set; }
        /// <summary>
        /// Damage to the ant
        /// </summary>
        public int damage { get; set; }
    }
}

