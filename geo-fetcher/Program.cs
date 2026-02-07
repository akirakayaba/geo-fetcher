using geo_fetcher.Client;
using geo_fetcher.DataReader;
using geo_fetcher.Utils;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace geo_fetcher
{
    internal class Program
    {
        static void Main(string[] args)
        {

            FileType format = FileType.none;
            /*home selcetion*/
            while (true) {
                /*print home function calls the main selection menu from UI class*/
                UI.print_home(format);

                Console.Write("Enter your selection : ");
                ConsoleKeyInfo selection = Console.ReadKey();
                /*validate selection if invalid continue*/;
                int _home_s = Helper.validate(selection, 3);
                if (_home_s == 0) continue;
                /*assign the correct file type*/
                Console.WriteLine();
                switch (_home_s)
                {
                    case 1: format = FileType.csv;  break;
                    case 2: format = FileType.json; break;
                    case 3: format = FileType.xml;  break;
                    default:format = FileType.none; break;
                }
                Console.Clear();
                break;
            }
            /*main options loop*/
            while (true) {
              
                /*print main menu options from UI*/
                UI.print_main_options(format);
                Console.Write("Enter your selection :");
                ConsoleKeyInfo main_selection = Console.ReadKey();

                int _main_s = Helper.validate(main_selection, 5);
                if (_main_s == 0) continue;

                switch (_main_s) {
                    case 1: Console.WriteLine("TBD"); break;
                    case 2: Console.WriteLine("TBD"); break;
                    case 3: Console.WriteLine("TBD"); break;
                    case 4: Console.WriteLine("TBD"); break;
                    case 5: Environment.Exit(0); break;
                }
            }
        }
    }
}
