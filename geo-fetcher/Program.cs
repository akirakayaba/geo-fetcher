using geo_fetcher.DataReader;

namespace geo_fetcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, List<CityInfo>> cities;
            DataModeler modeler = new DataModeler();
            cities = modeler.parse_file("canadacities.json", FileType.json);
            foreach (var c in cities)
            {
                Console.WriteLine(c.Key);
            }
        }
    }
}
