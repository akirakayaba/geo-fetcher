using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace geo_fetcher.DataReader
{
    [XmlRoot("canadian_cities")]
    public class CanadianCities
    {
        [XmlElement("canada_city")]
        public List<CityInfo>? Cities { get; set; }
    }
    public static class Deserializer
    {
        public static List<CityInfo> desirialise_json(string fileName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", fileName);
           
            try
            {
                // Parse one item:
                // CityInfo cityInfo = JsonSerializer.Deserialize<CityInfo>(JSONCCityContent);
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<CityInfo>>(json)
                ?? new List<CityInfo>();  // fallback if JSON is empty

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading or parsing {filePath}: {ex.Message}");
                var lines = File.ReadAllLines(filePath);
                Console.WriteLine("Likely failing JSON line:");

                return new List<CityInfo>();  // safe fallback
            }
        }
        public static List<CityInfo> desirialise_xml(string fileName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", fileName);

            try
            {
                using var stream = File.OpenRead(filePath);
                var serializer = new XmlSerializer(typeof(CanadianCities));
                var result = serializer.Deserialize(stream) as CanadianCities;
        
                return result?.Cities ?? new List<CityInfo>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading or parsing {filePath}: {ex.Message}");
                return new List<CityInfo>();
            }
        }

        public static List<CityInfo> desirialise_csv(string fileName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", fileName);

            var cities = new List<CityInfo>();

            try
            {
                var lines = File.ReadAllLines(filePath);

                /*to skip header*/
                foreach (var line in lines.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] thisLine = line.Split(',');

                    CityInfo cityInfo = new CityInfo();
                    cityInfo.id = int.Parse(thisLine[0]);
                    cityInfo.city = thisLine[1];
                    cityInfo.city_ascii = thisLine[2];
                    cityInfo.latitude = float.Parse(thisLine[3]);
                    cityInfo.longitude = float.Parse(thisLine[4]);
                    cityInfo.province_abbrev = thisLine[5];
                    cityInfo.province = thisLine[6];
                    cityInfo.capital = thisLine[7];
                    cityInfo.population = int.Parse(thisLine[8]);
                    cityInfo.density = float.Parse(thisLine[9]);

                    cities.Add(cityInfo);
                }

                return cities;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading CSV: {ex.Message}");
                return new List<CityInfo>();
            }
        }
    }
}
