namespace ConsoleApp4
{
    internal class Program
    {
        private static List<string> _list = new List<string>() {"asd", "asd2"};
        private static List<string> _options = new List<string>()
        {
            "-list",
            "-add",
            "-clear",
            "-remove",
            "-exit"
        };
        static void Main(string[] args)
        {
            //egy ciklus ami folyton meghívja a menüt
            while (true)
            {
                //menü futtatása
                MenuHandler();
            }
        }
        //egy függvény ami kezeli a menüt
        static void MenuHandler()
        {
            //ki kell írni egy menüt
            PrintMenu();
            string answer = ValidateAnswer();
            SwitchMenu(answer);
            Console.ReadKey();
        }

        //egy függvény ami kiírja a menüt
        static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("-list - Adatok listázása\n");
            Console.WriteLine("-add - Adatok létrehozása\n");
            Console.WriteLine("-clear - Lista tartalmának törlése\n");
            Console.WriteLine("-remove - Elem kitörlése a listából\n");
            Console.WriteLine("-exit - Kiléps\n");
        }

        static string ValidateAnswer()
        {
            while (true)
            {
                Console.WriteLine("Adj meg egy parancsot: ");
                string answer = Console.ReadLine().Trim(' ', ',', '.');
                if (_options.Contains(answer))
                {
                    return answer;
                }
                else
                {
                    Console.WriteLine("Helytelen parancs!");
                }
            }
        }


        //egy függvény ami megnézi melyik számot írtuk be
        static void SwitchMenu(string ans)
        {
            switch (ans)
            {
                case "-list":
                    Function1();
                    break;
                case "-add":
                    Function2();
                    break;
                case "-clear":
                    Function3();
                    break;
                case "-remove":
                    Function4();
                    break;
                case "-exit":
                    Function5();
                    break;
                default:
                    Console.WriteLine("Hibás menüpont került megadásra!");
                    break;
            }
        }

        //egy függvény az első funkcióra
        static void Function1()
        {
            Console.WriteLine("Lista tartalma: " + String.Join(' ', _list)); 
        }

        //egy függvény az második funkcióra
        static void Function2()
        {
            Console.WriteLine("Adj meg egy szöveget: ");
            string text = Console.ReadLine();
            _list.Add(text);
            Console.WriteLine("Sikeresen hozzáadva: " + text);
        }

        //egy függvény a harmadik funkcióra
        static void Function3()
        {
            _list.Clear();
            Console.WriteLine("A lista tartalma sikeresen törölve!");
        }

        //egy függvény a negyedik funkcióra
        static void Function4()
        {
            Console.WriteLine("Add meg amit törölni szeretnél: ");
            string textToRemove = Console.ReadLine();
            _list.Remove(textToRemove);
            Console.WriteLine("Sikeres törlés: " + textToRemove);
        }

        //egy függvény az ötödik funkcióra
        static void Function5()
        {
            Console.WriteLine("Kilépés...");
            Thread.Sleep(1000);
            Environment.Exit(0);
        }
    }
}
