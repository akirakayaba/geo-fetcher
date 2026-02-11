using geo_fetcher.Client;
using geo_fetcher.DataReader;
using geo_fetcher.DataWriter;
using geo_fetcher.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.DataManipulator
{
    public class Statistics
    {
        Dictionary<string, List<CityInfo>> cities;
        public EventHandler<PopulationChangeEvent>? OnPopulationChanged;
        string filename = string.Empty; FileType type = FileType.none;
        public Statistics(string filename, FileType type) {

            this.filename = filename;
            this.type = type;
            DataModeler modeler = new DataModeler();
            cities = modeler.parse_file(filename, type).OrderBy(c => c.Key).ToDictionary(c => c.Key, c => c.Value);
        }
        private List<CityInfo> GetProvinceCities(string abbrev)
        {
            return cities.Values
                .SelectMany(v => v)
                .Where(c => c.province_abbrev!.Equals(abbrev, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        private CityInfo? FindCity(string name)
        {
            return cities.Values.SelectMany(c => c)
                .FirstOrDefault(ci => ci.city!.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        private double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371; // Earth radius km
            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;
            lat1 *= Math.PI / 180;
            lat2 *= Math.PI / 180;

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2) *
                       Math.Cos(lat1) * Math.Cos(lat2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
        /*city methods*/
        public void ReportCityInformation()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0     CITY INFORMATION      Data Format: XML");
            Console.WriteLine("----------------------------------------------------------------------------------");

            Console.WriteLine();
            Console.Write("Enter city name: ");
            string input = Console.ReadLine() ?? "";
            while (true)
            {
                var matches = cities.Values
                    .SelectMany(v => v)
                    .Where(c => c.city!.Equals(input, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (matches.Count == 0)
                {
                    Console.Write($"'{input}' not found. Enter another city name: ");
                    input = Console.ReadLine() ?? "";
                    continue;
                }
                Console.WriteLine();
                Console.WriteLine($"Number of matches: {matches.Count}");

                for (int i = 0; i < matches.Count; i++)
                {
                    var c = matches[i];
                    Console.WriteLine();
                    Console.WriteLine($"{i + 1}. {c.city}, {c.province}");
                    Console.WriteLine();
                    Console.WriteLine(string.Format("{0,-15}{1}", "City Ascii:", c.city_ascii));
                    Console.WriteLine();
                    Console.WriteLine(string.Format("{0,-15}{1}", "Province:", c.province));
                    Console.WriteLine(string.Format("{0,-15}{1}", "Population:", c.population?.ToString("N0")));
                    Console.WriteLine(string.Format("{0,-15}{1}", "Pop. Density:", c.density?.ToString("N2")));
                    Console.WriteLine(string.Format("{0,-15}{1}", "Latitude:", c.lat));
                    Console.WriteLine(string.Format("{0,-15}{1}", "Longitude:", c.lng));
                }
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
        }
        public void ComparePopulationDensity()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0      COMPARE POPULATION DENSITY      Data Format: XML");
            Console.WriteLine("---------------------------------------------------------------------------------------------");

            Console.Write("Enter first city name: ");
            string first = Console.ReadLine() ?? "";

            Console.Write("Enter second city name: ");
            string second = Console.ReadLine() ?? "";

            CityInfo? c1 = FindCity(first);
            CityInfo? c2 = FindCity(second);

            if (c1 == null || c2 == null)
            {
                Console.WriteLine("One or both cities not found.");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            Console.WriteLine($"{c1.city}, {c1.province} has a population density of {c1.density:N0} people per sq. km.");
            Console.WriteLine($"{c2.city}, {c2.province} has a population density of {c2.density:N0} people per sq. km.");
            Console.WriteLine();
            if (c1.density > c2.density)
                Console.WriteLine($"{c1.city}, {c1.province} has the higher population density.");
            else if (c1.density < c2.density)
                Console.WriteLine($"{c2.city}, {c2.province} has the higher population density.");
            else
                Console.WriteLine("Both cities have equal population density.");

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ReportDistanceBetweenCities()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0      DISTANCE BETWEEN CITIES         Data Format: XML");
            Console.WriteLine("---------------------------------------------------------------------------------------------");

            Console.Write("Enter first city name: ");
            string first = Console.ReadLine() ?? "";

            Console.Write("Enter second city name: ");
            string second = Console.ReadLine() ?? "";

            var c1 = FindCity(first);
            var c2 = FindCity(second);

            if (c1 == null || c2 == null)
            {
                Console.WriteLine("One or both cities not found.");
                Console.ReadKey();
                return;
            }

            double distance = Haversine(
                c1.lat.Value, c1.lng.Value,
                c2.lat.Value, c2.lng.Value
            );

            Console.WriteLine($"Distance between {c1.city} and {c2.city}: {distance:F2} km");

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ShowCityOnMap()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0          SHOW CITY ON MAP        Data Format: XML");
            Console.WriteLine("-----------------------------------------------------------------------------------------");

            Console.Write("Enter city name: ");
            string input = Console.ReadLine() ?? "";

            var c = FindCity(input);
            if (c == null)
            {
                Console.WriteLine("City not found.");
                Console.ReadKey();
                return;
            }

            string url = $"https://www.latlong.net/c/?lat={c.lat}&long={c.lng}";
            Console.WriteLine("Browser window pops-up.");
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void AdjustCityPopulationWrapper()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0     ADJUST CITY POPULATION     Data Format: XML");
            Console.WriteLine("------------------------------------------------------------------------------------");
            Console.WriteLine();

            Console.Write("Enter city name: ");
            string input = Console.ReadLine() ?? "";

            AdjustCityPopulation(input);

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void AdjustCityPopulation(string cityName)
        {
            var city = FindCity(cityName);
            if (city == null)
            {
                Console.WriteLine("City not found.");
                return;
            }
            Console.WriteLine();
            Console.WriteLine($"Changing the population figure for {city.city}, {city.province}...");
            Console.WriteLine($"Current Population: {city.population?.ToString("N0")}");

            Console.Write("Revised Population: ");
            if (!int.TryParse(Console.ReadLine(), out int newPop))
            {
                Console.WriteLine("Invalid population.");
                return;
            }

            int oldPop = city.population ?? 0;
            float oldDensity = city.density ?? 0f;

            // Update population
            city.population = newPop;

            // Recalculate density proportionally
            if (oldPop > 0)
                city.density = oldDensity * ((float)newPop / oldPop);

            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", filename);
            Serializer.SaveToFile(type, filePath, cities);

            Console.WriteLine();
            Console.WriteLine(
                $"Population of {city.city}, {city.province} in XML file successfully changed from " +
                $"{oldPop.ToString("N0")} to {newPop.ToString("N0")}.");

            // Fire event
            OnPopulationChanged?.Invoke(this,
                new PopulationChangeEvent(
                    $"{city.city} population updated from {oldPop:N0} to {newPop:N0}. New density: {city.density}"
                ));
        }
        /*province methods*/
        public void ReportAllCities()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0      ALL CITIES           Data Format: XML");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.Write("Enter 2-letter province abbreviation: ");
            string prov = Console.ReadLine() ?? "";

            var list = GetProvinceCities(prov);

            if (list.Count == 0)
            {
                Console.WriteLine("No cities found.");
                Console.ReadKey();
                return;
            }

            string? provinceName = list[0].province;
            Console.WriteLine();
            Console.WriteLine($"The following cities are in {provinceName}...");
            Console.WriteLine();
            foreach (var c in list)
                Console.WriteLine(c.city);

            Console.WriteLine();
            Console.WriteLine($"{list.Count} cities found.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ReportLargestCity()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0      LARGEST CITY         Data Format: XML");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.Write("Enter 2-letter province abbreviation: ");

            string prov = Console.ReadLine() ?? "";

            var list = GetProvinceCities(prov);

            if (list.Count == 0)
            {
                Console.WriteLine("No cities found.");
                Console.ReadKey();
                return;
            }

            var largest = list.OrderByDescending(c => c.population).First();
            Console.WriteLine();
            Console.WriteLine($"The largest city in {largest.province} is {largest.city} with a population of {largest.population:N0}.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ReportSmallestCity()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0        SMALLEST CITY      Data Format: XML");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.Write("Enter 2-letter province abbreviation: ");
            string prov = Console.ReadLine() ?? "";

            var list = GetProvinceCities(prov);

            if (list.Count == 0)
            {
                Console.WriteLine("No cities found.");
                Console.ReadKey();
                return;
            }

            var smallest = list.OrderBy(c => c.population).First();
            Console.WriteLine();
            Console.WriteLine($"The smallest city in {smallest.province} is {smallest.city} with a population of {smallest.population:N0}.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ReportCapital()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0       CAPITAL CITY        Data Format: XML");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.Write("Enter 2-letter province abbreviation: ");
            string prov = Console.ReadLine() ?? "";

            var list = GetProvinceCities(prov);

            if (list.Count == 0)
            {
                Console.WriteLine("No cities found.");
                Console.ReadKey();
                return;
            }

            var capital = list.FirstOrDefault(c =>
                string.Equals(c.province_abbrev, prov, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.capital, "provincial", StringComparison.OrdinalIgnoreCase)
            );

            if (capital == null)
            {
                Console.WriteLine("No capital city found for this province.");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            Console.WriteLine($"The capital city of {capital.province} is {capital.city}.");
            Console.WriteLine($"Its coordinates are {capital.lat} degrees latitude, {capital.lng} degrees longitude.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        public void ReportProvincialPopulation()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0      PROVINCE POPULATION     Data Format: XML");
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.Write("Enter 2-letter province abbreviation: ");
            string prov = Console.ReadLine() ?? "";

            var list = GetProvinceCities(prov);

            if (list.Count == 0)
            {
                Console.WriteLine("No cities found.");
                Console.ReadKey();
                return;
            }

            long total = list.Sum(c => (long)(c.population ?? 0));
            Console.WriteLine();
            Console.WriteLine($"The total population of the {list.Count} cities in {list[0].province} is {total:N0}.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        /*general methods*/
        public void CitiesByLocation()
        {
            Console.Clear();
            Console.WriteLine("Canadian Cities Information System v1.0 CITIES BY LOCATION Data Format: XML");
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine();

            Console.WriteLine("1. North Of");
            Console.WriteLine("2. South Of");
            Console.WriteLine("3. West Of");
            Console.WriteLine("4. East Of");
            Console.WriteLine();
            Console.Write("Enter a direction as a number: ");

            string input = Console.ReadLine()?.Trim() ?? "";
            if (!int.TryParse(input, out int direction) || direction < 1 || direction > 4)
            {
                Console.WriteLine("Invalid selection.");
                Console.ReadKey();
                return;
            }

            // Correct label depending on what the user should enter
            bool isLat = (direction == 1 || direction == 2);
            string coordType = isLat ? "latitude" : "longitude";

            Console.Write($"Enter a {coordType}: ");
            string coordInput = Console.ReadLine()?.Trim() ?? "";
            if (!double.TryParse(coordInput, out double coord))
            {
                Console.WriteLine("Invalid coordinate.");
                Console.ReadKey();
                return;
            }

            List<CityInfo> allCities = cities.Values.SelectMany(v => v).ToList();
            List<CityInfo> result = new List<CityInfo>();

            switch (direction)
            {
                case 1: result = allCities.Where(c => c.lat > coord).ToList(); break; // North
                case 2: result = allCities.Where(c => c.lat < coord).ToList(); break; // South
                case 3: result = allCities.Where(c => c.lng < coord).ToList(); break; // West
                case 4: result = allCities.Where(c => c.lng > coord).ToList(); break; // East
            }

            string directionText = direction switch
            {
                1 => "north of",
                2 => "south of",
                3 => "west of",
                4 => "east of",
                _ => ""
            };

            Console.WriteLine();
            Console.WriteLine($"Found {result.Count} cities {directionText} {coord}°{(isLat ? "N latitude" : " longitude")}...");
            Console.WriteLine();

            foreach (var c in result)
            {
                Console.WriteLine($"{c.city}, {c.province}");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
