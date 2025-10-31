using System.Collections.Generic;

namespace WaterJugAPI.Models
{
    public class WaterJugResponse
    {
        public List<Step> Solution { get; set; } = new();
    }
}
