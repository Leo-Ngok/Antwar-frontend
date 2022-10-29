using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Helper;
using UnityEngine.Tilemaps;

namespace Models
{
    public class BarrackController : BaseController
    {
        public Building barrack;
        private Animator anim;
        public int i = 0;
        /// <summary>
        /// Display animation
        /// </summary>
        /// 
        void Start()
        {
        }


        public override Point Position
        {
            set
            {
                barrack.pos = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value, tilemap);
                //gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return barrack.pos; }
        }

        public void Setup(Building barrack,Tilemap tilemap)
        {
            this.tilemap = tilemap;
            this.barrack = barrack;
            this.Position = barrack.pos;
            this.barrack.id = barrack.id;
            anim = GetComponent<Animator>();
        }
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
 
            anim.SetBool("up_load", true);
            // TODO: Implement.
        }

        /// <summary>
        /// Display animations that the barrack is being demolished.
        /// </summary>
        public void Demolish()
        {
            anim.SetBool("delete", true);
            // TODO: Implement
        }
    }
}

