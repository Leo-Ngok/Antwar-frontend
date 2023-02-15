using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Tilemaps;
using Helper;

namespace Models
{
    public class TowerController : BaseController
    {
        public Building tower;
        float zAngle;
        public GameObject[] bullet;
        Vector3 mouseWorldPosition, targetPosition;
        public int grade = 0;

        public override Point Position
        {
            set
            {
                tower.pos = value;
                TileController.StoreBuilding(value, this);
                gameObject.transform.position = Utilities.FromAbsCoordinate(value, tilemap);
                //gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return tower.pos; }
        }
        public override void Setup(Base tower, Tilemap tilemap)
        {
            this.tilemap = tilemap;
            this.tower = (Building) tower;
            this.Position = tower.pos;
            switch (this. tower.Type)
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
            if (this.tower.player == 1)
                sp.color = Color.red;
            else
                sp.color = Color.blue;
        }

        public override void Set(Base tower)
        {
            this.tower = (Building) tower;
            switch (this.tower.Type)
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
            Vector3 target = ant.gameObject.transform.position;
            Instantiate(bullet[grade], (transform.position + target) / 2, transform.rotation);
            bullet[grade].transform.up = -target + bullet[0].transform.position;
            float dis = (transform.position - target).sqrMagnitude / 10;
            bullet[grade].GetComponent<SpriteRenderer>().size = new Vector2(bullet[0].GetComponent<SpriteRenderer>().size.x, dis);
            ant.Hurt(antHitpoint);
        }
        public void AttackPoint(Vector3 target)
        {

            Instantiate(bullet[0], (transform.position + target) / 2, transform.rotation);
            bullet[0].transform.up = -target + bullet[0].transform.position;
            Debug.Log(bullet[0].GetComponent<SpriteRenderer>().size.x);
            Debug.Log(bullet[0].GetComponent<SpriteRenderer>().size.y);
            float dis = (transform.position - target).sqrMagnitude / 10;
            Debug.Log(dis);
            bullet[0].GetComponent<SpriteRenderer>().size = new Vector2(bullet[0].GetComponent<SpriteRenderer>().size.x, dis);
        }

        /// <summary>
        /// Display animation
        /// </summary>
        public void Deploy()
        {
            // TODO: (Suggestion:) Add component animator in the prefab, and play the animation here

            Debug.Log("Tower ID " + tower.id + " built.");
        }

        /// <summary>
        /// Display animation for a tower being upgraded.
        /// </summary>
        /// <param name="targetLevel">level desired to be upgraded to.</param>
        public void Upgrade(int targetLevel)
        {
            // TODO: Implement.
            this.grade = targetLevel;
        }

        /// <summary>
        /// Display animations that the barrack is being demolished.
        /// </summary>
        public void Demolish()
        {
            if (gameObject != null) { 
                Destroy(gameObject);
                TileController.StoreBuilding(Position, null);
                Debug.Log("Tower ID " + tower.id + " destroyed.");
            }
            // TODO: Implement.
        }
        public void Update()
        {
            
        }
        public override int ID
        {
            get { return tower.id; }
        }
    }
}

