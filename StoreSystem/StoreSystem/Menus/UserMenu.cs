using StoreSystem.Services;

namespace StoreSystem.Menus
{
    internal class UserMenu
    {
        private static UserService _userService = new();

        public static void Start()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("=== User Menu ===");
                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Logout");
                    Console.WriteLine("4. Add Balance");
                    Console.WriteLine("5. View Profile");
                    Console.WriteLine("6. Exit");
                    string key = Console.ReadLine();
                    switch (key)
                    {
                        case "1": _userService.Register(); break;
                        case "2": _userService.Login(); break;
                        case "3": _userService.Logout(); break;
                        case "4":
                            if (UserService.CurrentUser == null) throw new Exception("Login first.");
                            Console.Write("Amount: "); double.TryParse(Console.ReadLine(), out var amt);
                            _userService.AddBalance(UserService.CurrentUser.Id, amt);
                            break;
                        case "5": 
                            if (UserService.CurrentUser == null) throw new Exception("Login first.");
                            int count = OrderMenu.GetOrderService().GetOrderCount(UserService.CurrentUser.Id);
                            _userService.ViewProfile(UserService.CurrentUser.Id, count);
                            break;
                        case "6": return;
                        default: Console.WriteLine("Invalid"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}