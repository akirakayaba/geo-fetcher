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
    public static class ProvincePage
    {
        public static void province_options(string fileName, FileType t)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine($"Canadian Cities Information System v1.0                          Data Format: {t.ToString()}");
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("Province options...");
                Console.WriteLine();
                Console.WriteLine("1.All Cities");
                Console.WriteLine("2.Largest City");
                Console.WriteLine("3.Smallest City");
                Console.WriteLine("4.Capital City");
                Console.WriteLine("5.Province Population");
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
                        case 1: stat.ReportAllCities(); break;
                        case 2: stat.ReportLargestCity(); break;
                        case 3: stat.ReportSmallestCity(); break;
                        case 4: stat.ReportCapital(); break;
                        case 5: stat.ReportProvincialPopulation(); break;
                        case 6: return;
                    }
                    Console.Clear();
                    break;
                }
            }
        }
    }
}

