using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Models
{
    public class BarrackController : BaseController
    {
        private Building barrack;
        /// <summary>
        /// Display animation
        /// </summary>
        public void Deploy()
        {
            // TODO: (Suggestion:) Add component animator in the prefab, and play the animation here
        }

        /// <summary>
        /// Display animation for a tower being upgraded.
        /// </summary>
        /// <param name="targetLevel">level desired to be upgraded to.</param>
        public void Upgrade(int targetLevel)
        {
            // TODO: Implement.
        }

        /// <summary>
        /// Display animations that the barrack is being demolished.
        /// </summary>
        public void Demolish()
        {
            // TODO: Implement
        }
    }
}

