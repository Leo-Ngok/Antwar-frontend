using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Models
{
    public abstract class BaseController : MonoBehaviour
    {
        private Base _base;
        /// <summary>
        /// An example. Should be overriden in actual implementation.
        /// At least `_base' should be replaced by the data model
        /// of derived class.
        /// </summary>
        public virtual Point Position
        {
            set
            {
                _base.Position = value;
                gameObject.transform.position = Utilities.FromAbsCoordinate(value);
            }
            get { return _base.Position; }
        }
    }
}

