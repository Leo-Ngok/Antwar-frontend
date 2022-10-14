using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Models
{
    public class AntController : BaseController
    {
        private Ant ant;

        // TODO: Override Position property of the BaseController to implement animations

        /// <summary>
        /// Mimic the ant being hurt by defense tower.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int hp)
        {
            ant.Hitpoint = hp;
            if(ant.Hitpoint <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// The ant is killed by defense tower.
        /// </summary>
        void Die()
        {
            // TODO: Call Destroy to hide the ant.
        }
    }
}

