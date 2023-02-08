using Helper;
using System;

namespace Models
{
    public class Prop 
    {
        public int type { get; set; }
        public int start { get; set; }
        [Obsolete]
        public int time { get; set; } // modify to start once backend is ready.
        public Point pos { get; set; }
    }
}


