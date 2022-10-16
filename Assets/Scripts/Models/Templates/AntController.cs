using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Helper;
namespace Models
{
    public class AntController : BaseController
    {
        private Ant ant;
        public override Point Position
        {
            set
            {
                ant.Position = value;
                //gameObject.transform.position = Utilities.FromAbsCoordinate(value);
                gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return ant.Position; }
        }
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

