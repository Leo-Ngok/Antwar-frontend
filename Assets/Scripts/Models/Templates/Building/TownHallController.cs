using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Models;

namespace Models
{
    public class TownHallController : BaseController
    {
        private Building townHall;
        public Slider hpslider;
        public int test;
        //public int HP { get { return townHall.hp; } private set { townHall.hp = HP; } }
        public void Start()
        {
            // townHall = new Building();
            hpslider.value = 1.0f;
        }
        // <summary>
        /// Mimic the town hall being hurt by an ant.
        /// </summary>
        /// <param name="hp">REMAINING Hitpoint</param>
        public void Hurt(int hp)
        {
            townHall.hp = hp;
            hpslider.value = (float)townHall.hp / 100;
            if (townHall.hp <= 0)
            {
                Demolish();
            }
        }

        /// <summary>
        /// Display animations that the town hall is being demolished.
        /// </summary>
        void Demolish()
        {
            // TODO: Call Destroy to hide the townhall.
            // You may implement game-ending criterion here
        }

        // for test
        //public void Update()
        //{
        //    test = (test + 10) % 100;
        //    Hurt(test);
        //}
    }
}

