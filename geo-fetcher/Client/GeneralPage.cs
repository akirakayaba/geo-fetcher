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
    public static class GeneralPage
    {

        public static void general_options(string fileName, FileType t)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine($"Canadian Cities Information System v1.0                          Data Format: {t.ToString()}");
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("General options...");
                Console.WriteLine();
                Console.WriteLine("1.Cities by Location");
                Console.WriteLine("2.Back to Main Options");
                Console.WriteLine();

                while (true)
                {
                    Console.Write("Enter your selection :");
                    ConsoleKeyInfo selection = Console.ReadKey();

                    int _s = Helper.validate(selection, 2);
                    if (_s == 0) continue;
                    Statistics stat = new Statistics(fileName, t);
                    switch (_s)
                    {
                        case 1: stat.CitiesByLocation(); break;
                        case 2: return;
                    }
                    Console.Clear();
                    break;
                }
            }
        }
    }
}
