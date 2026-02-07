using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geo_fetcher.Utils
{
    public static class Helper
    {
        public static int validate(ConsoleKeyInfo selection, int g) {
            int s = 0;
            if (char.IsDigit(selection.KeyChar))
            {

                s = int.Parse(selection.KeyChar.ToString());
                if (s <= 0 || s > g)
                {
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------------------------------");
                    Console.WriteLine("invalid selecetion please enter a number between 1 and 3. Try again.");
                    Console.WriteLine("----------------------------------------------------------------------------------");
                    return 0;
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine("invalid selecetion please enter a number between 1 and 3. Try again.");
                Console.WriteLine("----------------------------------------------------------------------------------");
                return 0;
            }
            return s;
        }
    }
}
