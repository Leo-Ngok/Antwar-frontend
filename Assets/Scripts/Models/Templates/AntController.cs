using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Helper;
using UnityEngine.Tilemaps;

namespace Models
{
    public class AntController : BaseController
    {
        public Ant ant;
        bool moving = false;
        Vector3 fromPos, toPos, velocity;
        float dt = 0.0f;
        const float totalTime = 0.5f, epsilon = 1e-7f;
        public override Point Position
        {
            set
            {
                ant.pos = value;
                fromPos = gameObject.transform.position;
                toPos = Utilities.FromAbsCoordinate(value, tilemap);
                velocity = (1 / totalTime) * (toPos - fromPos);
                moving = true;
                dt = 0.0f;
                //gameObject.transform.position = new Vector3(1,1,1);
            }
            get { return ant.pos; }
        }
        // TODO: Override Position property of the BaseController to implement animations
        /// <summary>
        /// Mimic the ant being hurt by defense tower.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int damage)
        {
            ant.hp -= damage;
            Debug.Log("Ant ID "+ ant.id +" has remaining hitpoint "+ ant.hp);
            if (Dead())
            {
                Kill();
            }
        }

        /// <summary>
        /// The ant is killed by defense tower.
        /// </summary>
        void Kill()
        {
            // TODO: Call Destroy to hide the ant.
            if(gameObject != null)
            {
                Destroy(gameObject);
                Debug.Log("Ant ID " + ant.id + " killed.");
            }
        }
        public bool Dead()
        {
            return ant.hp <= 0 || ant.status != Ant.State.alive;
        }


        public override void Setup(Base ant, Tilemap tilemap)
        {
            this.ant = (Ant)ant;
            this.tilemap = tilemap;
            gameObject.transform.position = Utilities.FromAbsCoordinate(this.ant.pos, tilemap);

            SpriteRenderer sp = this.gameObject.GetComponent<SpriteRenderer>();
            if (this.ant.player == 1)
            {
                sp.color = new Color(100, 0, 0);
                this.gameObject.transform.Rotate(180.0f, 0.0f, 0.0f, Space.World);
            }
            else
                sp.color = new Color(0, 0, 100);
        }

        public override void Set(Base ant)
        {
            this.ant = (Ant)ant;
            Position = this.ant.pos;
            if(Dead())
            {
                Kill();
            }
        }
        private void Update()
        {
            if (moving)
            {
                dt += Time.deltaTime;
                gameObject.transform.position += Time.deltaTime * velocity; 
            }
            if (dt >= totalTime)
            {
                moving = false;
            }
        }

        
    }
}

