using StoreSystem.Services;

namespace StoreSystem.Menus
{
    internal class OrderMenu
    {
        private static OrderService _orderService = new();
        public static OrderService GetOrderService() => _orderService;

        public static void Start(int userId, ProductService productService)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("=== Order Menu ===");
                    Console.WriteLine("1. Checkout");
                    Console.WriteLine("2. View Orders");
                    Console.WriteLine("3. Exit");
                    string key = Console.ReadLine();
                    switch (key)
                    {
                        case "1":
                            var cartItems = CartMenu.GetCart(userId);
                            _orderService.Checkout(userId, cartItems, productService);
                            break;
                        case "2": _orderService.ViewOrders(userId); break;
                        case "3": return;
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