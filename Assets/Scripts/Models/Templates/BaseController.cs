using Helper;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Models
{
    public abstract class BaseController : MonoBehaviour
    {
        private Base _base;

        protected Tilemap tilemap;
        /// <summary>
        /// An example. Should be overriden in actual implementation.
        /// At least `_base' should be replaced by the data model
        /// of derived class.
        /// </summary>
        public virtual Point Position
        {
            set
            {
                _base.pos = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value, tilemap);
            }
            get { return _base.pos; }
        }

        public virtual void Setup(Base _base, Tilemap tilemap)
        {
            this._base = _base;
            this.tilemap = tilemap;
            this.Position = _base.pos;
        }
        public virtual void Set(Base _base)
        {
            this._base = _base;
            this.Position = _base.pos;
        }
        public virtual int ID
        {
            get
            {
                return _base.id;
            }
            private set
            {
               
            }
        }
    }
}

