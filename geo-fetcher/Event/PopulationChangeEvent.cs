using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.Event
{
    public class PopulationCahangeEvent : EventArgs
    {
        public string message { get; set; }
        public PopulationCahangeEvent(string message) { 
            this.message = message;
        }
    }
}
