using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Message
{
    public int Type { get; set; }
    public long Timestamp { get; set; }
    public IList<int> Coord { get; set; }
    public int HashCode { get; set; }
    public Message()
    {
        Coord = new List<int>();
    }
}
