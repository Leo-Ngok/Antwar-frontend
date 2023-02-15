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
                TileController.StoreBuilding(value, this);
                barrack.pos = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value, tilemap);
                //gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return barrack.pos; }
        }

        public override void Setup(Base barrack,Tilemap tilemap)
        {
            this.tilemap = tilemap;
            this.barrack = (Building) barrack;
            this.Position = barrack.pos;
            anim = GetComponent<Animator>();
            switch (this.barrack.Type)
            {
                case Building.Behavior.Demolish:
                    Demolish();
                    break;
                case Building.Behavior.Nil:
                    break;
                case Building.Behavior.Deploy:
                    Deploy();
                    break;
            }

            SpriteRenderer sp = this.gameObject.GetComponent<SpriteRenderer>();
            if (this.barrack.player == 1)
                sp.color = new Color(200,0,0);
            else
                sp.color = new Color(0, 0, 200);
        }

        public override void Set(Base barrack)
        {
            this.barrack = (Building)barrack;
            switch (this.barrack.Type)
            {
                case Building.Behavior.Demolish:
                    Demolish();
                    break;
                case Building.Behavior.Nil:
                    break;
                case Building.Behavior.Deploy:
                    Deploy();
                    break;
            }

        }
        public void Deploy()
        {
            // TODO: (Suggestion:) Add component animator in the prefab, and play the animation here
            Debug.Log("Barrack ID " + barrack.id + " built.");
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
            // TODO: Implement
            if(gameObject != null)
            {
                anim.SetBool("delete", true);
                Destroy(gameObject);
                TileController.StoreBuilding(Position, null);
                Debug.Log("Barrack ID " + barrack.id + " destroyed.");
            }
        }
        public override int ID
        {
            get { return barrack.id; }
        }
    }
}

