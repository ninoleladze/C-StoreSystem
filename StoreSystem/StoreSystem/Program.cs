using StoreSystem.Menus;
using StoreSystem.Services;

namespace StoreSystem
{
    internal class Program
    {
        static void Main(string[] arg)
        {
            UserService.SeedAdmin();

            var productService = ProductMenu.GetService();

            while (true)
            {
                Console.WriteLine("=== Main Menu ===");
                Console.WriteLine("1. User Menu");
                Console.WriteLine("2. Product Menu");
                Console.WriteLine("3. Cart Menu");
                Console.WriteLine("4. Order Menu");
                Console.WriteLine("0. Exit");
                string key = Console.ReadLine();
                switch (key)
                {
                    case "1": UserMenu.Start(); break;
                    case "2": ProductMenu.Start(); break;
                    case "3":
                        if (UserService.CurrentUser != null)
                            CartMenu.Start(UserService.CurrentUser.Id, productService);
                        else Console.WriteLine("Login first.");
                        break;
                    case "4":
                        if (UserService.CurrentUser != null)
                            OrderMenu.Start(UserService.CurrentUser.Id, productService);
                        else Console.WriteLine("Login first.");
                        break;
                    case "0": return;
                    default: Console.WriteLine("Invalid"); break;
                }
            }
        }
    }
}