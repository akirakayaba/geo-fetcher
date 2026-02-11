using geo_fetcher.DataReader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.DataWriter
{
    public static class Serializer
    {
        public static void SaveToFile(FileType originalType, string originalFilename, Dictionary<string, List<CityInfo>> cities)
        {
            switch (originalType)
            {
                case FileType.xml:
                    SaveToXml(originalFilename, cities);
                    break;

                case FileType.csv:
                    SaveToCsv(originalFilename, cities);
                    break;

                case FileType.json:
                    SaveToJson(originalFilename, cities);
                    break;
            }
        }
        private static void SaveToXml(string path, Dictionary<string, List<CityInfo>> cities)
        {
            var allCities = cities.Values.SelectMany(v => v).ToList();

            var doc = new System.Xml.XmlDocument();
            var root = doc.CreateElement("cities");
            doc.AppendChild(root);

            foreach (var c in allCities)
            {
                var cityNode = doc.CreateElement("city");

                void AddNode(string name, string value)
                {
                    var node = doc.CreateElement(name);
                    node.InnerText = value ?? "";
                    cityNode.AppendChild(node);
                }

                AddNode("id", c.id.ToString());
                AddNode("city", c.city);
                AddNode("city_ascii", c.city_ascii);
                AddNode("lat", c.lat?.ToString());
                AddNode("lng", c.lng?.ToString());
                AddNode("province_abbrev", c.province_abbrev);
                AddNode("province", c.province);
                AddNode("capital", c.capital);
                AddNode("population", c.population?.ToString());
                AddNode("density", c.density?.ToString());

                root.AppendChild(cityNode);
            }

            doc.Save(path);
        }

        private static void SaveToCsv(string path, Dictionary<string, List<CityInfo>> cities)
        {
            var allCities = cities.Values.SelectMany(v => v).ToList();

            var sb = new StringBuilder();

            sb.AppendLine("id,city,city_ascii,lat,lng,province_abbrev,province,capital,population,density");

            foreach (var c in allCities)
            {
                sb.AppendLine($"{c.id},{c.city},{c.city_ascii},{c.lat},{c.lng}," +
                              $"{c.province_abbrev},{c.province},{c.capital}," +
                              $"{c.population},{c.density}");
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static void SaveToJson(string path, Dictionary<string, List<CityInfo>> cities)
        {
            var allCities = cities.Values.SelectMany(v => v).ToList();

            string json = System.Text.Json.JsonSerializer.Serialize(
                allCities,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(path, json);
        }
    }
}
