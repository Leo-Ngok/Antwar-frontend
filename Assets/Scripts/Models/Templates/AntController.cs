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
        float moveTo = 10000000000001;
        bool moving = false;
        double startTime;
        const double DELTA = 0.05;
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
        public GameObject antPrefeb;
        Quaternion initQuaternion = new Quaternion(0, 0, 0, 0);
        public GameObject AntBorn(Vector3 position)
        {
            GameObject newAnt = GameObject.Instantiate(antPrefeb, position, initQuaternion) as GameObject;
            return newAnt;
        }
        /// <summary>
        /// Mimic the ant being hurt by defense tower.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int damage)
        {
            ant.hp -= damage;
            Debug.Log(ant.hp);
            if (ant.hp <= 0)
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
            DestroyImmediate(antPrefeb);
        }

        public void Setup(Ant ant, Tilemap tilemap)
        {
            this.ant = ant;
            this.tilemap = tilemap;
            this.Position = ant.pos;
        }
        public void Move(Vector3 position)
        {
            if (position.x != transform.position.x) moveTo = (position.y - transform.position.y) / (position.x - transform.position.x);
            else moveTo = position.y > transform.position.y ? 10000000000000 : -10000000000000;
        }
        private void Update()
        {
            if (moveTo < 10000000000001 && !moving)
            {
                moving = true;
                startTime = Time.time;
            }
            if (moving)
            {
                Vector3 delta = new Vector3(
                    1.0f / Mathf.Sqrt(moveTo * moveTo + 1.0f) * ant.speed / 200f,
                    moveTo / Mathf.Sqrt(moveTo * moveTo + 1.0f) * ant.speed / 200f,
                    0f
                );
                print(delta);
                print(moveTo);
                transform.position -= delta;
            }
            if (Time.time - startTime >= 1)
            {
                moving = false;
                moveTo = 10000000000001;
            }
        }
        public void demo()
        {
            Vector3 mo = new Vector3(-3, 4, 0);
            Move(mo);
        }
    }
}

