using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.Event
{
    public class PopulationChangeEvent : EventArgs
    {
        public string message { get; set; }
        public PopulationChangeEvent(string message) { 
            this.message = message;
        }
    }
}
