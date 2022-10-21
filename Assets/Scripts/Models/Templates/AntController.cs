using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Helper;
using UnityEngine.Tilemaps;

namespace Models
{
    public class AntController : BaseController
    {
        private Ant ant;
        public override Point Position
        {
            set
            {
                ant.pos = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value, tilemap);
                //gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return ant.pos; }
        }
        // TODO: Override Position property of the BaseController to implement animations

        /// <summary>
        /// Mimic the ant being hurt by defense tower.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int hp)
        {
            ant.hp = hp;
            if(ant.hp <= 0)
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

        public void Setup(Ant ant, Tilemap tilemap)
        {
            this.ant = ant;
            this.tilemap = tilemap;
            this.Position = ant.pos;
        }
    }
}

