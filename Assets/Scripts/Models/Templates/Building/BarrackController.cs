using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Models
{
    public class BarrackController : BaseController
    {
        public Building barrack;
        // public Animation anim;
        public Animator anim;
        public bool tmp=false;
        /// <summary>
        /// Display animation
        /// </summary>
        public void Start () {
             anim = GetComponent<Animator>();
             anim.SetBool("click",false);

        }
        public void Update(){
             if(Input.GetMouseButton(0)){
                anim.SetBool("click",!tmp);
                tmp = !tmp;
             }
        }
        public void Deploy()
        {
            if(Input.GetMouseButton(0)){
                anim.SetBool("click",!tmp);
                tmp = !tmp;
             }
            anim.SetBool("click",false);
        }
        public override Point Position{
            set
            {
                if (barrack == null) barrack = new Building();
                barrack.Position = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value);
            }
            get { return barrack.Position; }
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
            // TODO: Implement
        }
    }
}

