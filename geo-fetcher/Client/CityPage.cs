using geo_fetcher.DataManipulator;
using geo_fetcher.DataReader;
using geo_fetcher.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.Client
{
    public static class CityPage
    {
        public static void city_options(string fileName, FileType t) {
            while(true){
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine($"Canadian Cities Information System v1.0                          Data Format: {t.ToString()}");
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("City options...");
                Console.WriteLine();
                Console.WriteLine("1.City Information");
                Console.WriteLine("2.Compare Population Density");
                Console.WriteLine("3.Distance Between Cities");
                Console.WriteLine("4.Show City on Map");
                Console.WriteLine("5.Adjust Population");
                Console.WriteLine("6.Back to Main Options");
                Console.WriteLine();

                while (true)
                {
                    Console.Write("Enter your selection :");
                    ConsoleKeyInfo selection = Console.ReadKey();

                    int _s = Helper.validate(selection, 6);
                    if (_s == 0) continue;
                    Statistics stat = new Statistics(fileName, t);
                    switch (_s)
                    {
                        case 1: stat.ReportCityInformation(); break;
                        case 2: stat.ComparePopulationDensity(); break;
                        case 3: stat.ReportDistanceBetweenCities(); break;
                        case 4: stat.ShowCityOnMap(); break;
                        case 5: stat.AdjustCityPopulationWrapper(); break;
                        case 6: return;
                    }
                    Console.Clear();
                    break;
                }
            }
        }
    }
}
