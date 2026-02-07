using geo_fetcher.DataReader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace geo_fetcher.Client
{
    public static class UI
    {
        public static void print_home(FileType t) {
            Console.WriteLine();
            Console.WriteLine($"Canadian Cities Information System v1.0                          Data Format: {t.ToString()}");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("Data source selection");
            Console.WriteLine();
            Console.WriteLine("1. CSV  - canadacities.csv");
            Console.WriteLine("2. JSON - canadacities.json");
            Console.WriteLine("3. XML  - canadacities.xml");
            Console.WriteLine();
        }
        public static void print_main_options(FileType t) {
            Console.WriteLine();
            Console.WriteLine($"Canadian Cities Information System v1.0                          Data Format: {t.ToString()}");
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("Main options...");
            Console.WriteLine();
            Console.WriteLine("1.Query by City");
            Console.WriteLine("2.Query by Province");
            Console.WriteLine("3.General Queries");
            Console.WriteLine("4.Change Data Source");
            Console.WriteLine("5.Exit the Program");
            Console.WriteLine();
        }
    }
}
