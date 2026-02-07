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
            string file_name = "none";
            bool CF = true;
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
                    case 1: format = FileType.csv; file_name = "canadacities.csv"; break;
                    case 2: format = FileType.json; file_name = "canadacities.json"; break;
                    case 3: format = FileType.xml; file_name = "canadacities.xml"; break;
                    default:format = FileType.none; file_name = "none"; break;
                }
                CF = true;
                Console.Clear();
                

                /*main options loop*/
                while (CF)
                {

                    Console.Clear();
                    /*print main menu options from UI*/
                    UI.print_main_options(format);
                    Console.Write("Enter your selection :");
                    ConsoleKeyInfo main_selection = Console.ReadKey();

                    int _main_s = Helper.validate(main_selection, 5);
                    if (_main_s == 0) continue;

                    switch (_main_s)
                    {
                        case 1: CityPage.city_options(file_name, format); break;
                        case 2: ProvincePage.province_options(file_name, format); break;
                        case 3: GeneralPage.general_options(file_name, format); break;
                        case 4: CF = false; break;
                        case 5: Environment.Exit(0); break;
                    }
                    Console.Clear();
                }

            }
        }
    }
}
