using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static geo_fetcher.DataReader.DataModeler;

namespace geo_fetcher.DataReader
{
    public enum FileType { none, csv, json, xml};
    public class DataModeler
    {
        public Dictionary<string, List<CityInfo>>? city_list;
        private void build_dictionary(List<CityInfo> cities)
        {
            city_list = new Dictionary<string, List<CityInfo>>(StringComparer.OrdinalIgnoreCase);

            foreach (var city in cities)
            {
                string key = city.city_ascii ?? city.city ?? "unknown";

                if (!city_list.ContainsKey(key))
                    city_list[key] = new List<CityInfo>();

                city_list[key].Add(city);
            }
        }
        public void parse_json(string file_name) {

            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.
            using a collection of cities since same name canreffer to more than once city*/
            List<CityInfo> cities = Deserializer.desirialise_json(file_name);
            build_dictionary(cities);
        }
        public void parse_xml(string file_name)
        {
            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.
            using a collection of cities since same name canreffer to more than once city*/
            List<CityInfo> cities = Deserializer.desirialise_xml(file_name);
            build_dictionary(cities);
        }
        public void parse_csv(string file_name)
        {
            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.
            using a collection of cities since same name canreffer to more than once city*/
            List<CityInfo> cities = Deserializer.desirialise_csv(file_name);
            build_dictionary(cities);
        }
        public delegate void Parser(string file_name);
        public Dictionary<string, List<CityInfo>> parse_file(string file_name, FileType type) { 
            city_list = new Dictionary<string, List<CityInfo>>();

            Parser _parser;

            switch (type) {
                case FileType.csv:
                    _parser = parse_csv;
                    break;
                case FileType.json:
                    _parser = parse_json;
                    break;
                case FileType.xml:
                    _parser = parse_xml;
                    break;
                default:
                    throw new Exception("Unknown file type");
            }
            /*invoke - method*/
            _parser(file_name);

            return city_list;
        }
        
    }
}
