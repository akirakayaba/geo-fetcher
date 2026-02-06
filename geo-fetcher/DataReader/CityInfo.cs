using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.DataReader
{
    public class CityInfo
    {
        public int id { get; set; }
        public string city { get; set; } = "";
        public string city_ascii { get; set; } = "";
        public float lat { get; set; }
        public float lng { get; set; }
        public string province_abbrev { get; set; } = "";
        public string province { get; set; } = "";
        public object capital { get; set; } = "";
        public int population { get; set; }
        public float density { get; set; }
    }
}
