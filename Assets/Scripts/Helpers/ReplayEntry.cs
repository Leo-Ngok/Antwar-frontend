
using System.Collections.Generic;

namespace Helper
{
    public class ReplayEntry
    {
        public List<ActionRequest> op0 { get; set; }
        public List<ActionRequest> op1 { get; set; }
        public RenderDatum round_state { get; set; }
    }

}
