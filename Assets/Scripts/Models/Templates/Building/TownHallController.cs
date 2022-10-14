using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Models
{
    public class TownHallController : BaseController
    {
        private Building townHall;

        // <summary>
        /// Mimic the town hall being hurt by an ant.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int hp)
        {
            townHall.Hitpoint = hp;
            if (townHall.Hitpoint <= 0)
            {
                Demolish();
            }
        }

        /// <summary>
        /// Display animations that the town hall is being demolished.
        /// </summary>
        void Demolish()
        {
            // TODO: Call Destroy to hide the townhall.
            // You may implement game-ending criterion here
        }
    }
}

