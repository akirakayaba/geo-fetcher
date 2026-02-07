using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace geo_fetcher.DataReader
{
    public class CityInfo
    {
        [XmlElement("id")]
        public int? id { get; set; }

        [XmlElement("city")]
        public string? city { get; set; }

        [XmlElement("city_ascii")]
        public string? city_ascii { get; set; }

        [XmlElement("lat")]
        public float? latitude { get; set; }

        [XmlElement("lng")]
        public float? longitude { get; set; }

        [XmlElement("province_abbrev")]
        public string? province_abbrev { get; set; }

        [XmlElement("province")]
        public string? province { get; set; }

        [XmlElement("capital")]
        public string? capital { get; set; }

        [XmlElement("population")]
        public int? population { get; set; }

        [XmlElement("density")]
        public float? density { get; set; }

    }
}
