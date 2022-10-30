using Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Helpers
{
    public class JudgerData
    {
        public int player { get; set; }
        public List<ActionRequest> op { get; set; }
        public JudgerData()
        {
            op = new List<ActionRequest>();
        }
    }
    public class Actions
    {
        public int type { get; set; }
        public int id { get; set; }
        public int args { get; set; }
        public Point pos { get; set; }
    }
}
