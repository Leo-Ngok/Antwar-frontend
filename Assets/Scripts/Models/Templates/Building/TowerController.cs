using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Models
{
    public class TowerController : BaseController
    {
        private Building tower;
                       
        /// <summary>
        /// Attack an ant 
        /// </summary>
        /// <param name="ant">Instance of an ant</param>
        /// <param name="antHitpoint">REMAINING hitpoint of the ant</param>
        public void Attack(AntController ant, int antHitpoint)
        {
            // TODO: Read coordinate of ant and then display animation indicating
            // the ant is being attacked.
            // TODO: Call Ant::Hurt(antHitpoint);
        }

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
            // TODO: Implement.
        }
    }
}

