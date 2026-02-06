using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static geo_fetcher.DataReader.DataModeler;

namespace geo_fetcher.DataReader
{
    public enum FileType { csv, json, xml};
    public class DataModeler
    {
        public Dictionary<string, CityInfo>? city_list;
        public void parse_json(string file_name) {
            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.*/
        }
        public void parse_xml(string file_name)
        {
            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.*/
        }
        public void parse_csv(string file_name)
        {
            /*The key field for
            the dictionary will be the ascii versionof the city name (City_Ascii) and its
             value field will be the city's information.*/
        }
        public delegate void Parser(string file_name);
        public Dictionary<string, CityInfo> parse_file(string file_name, FileType type) { 
            city_list = new Dictionary<string, CityInfo>();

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
