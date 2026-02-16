using StoreSystem.Services;

namespace StoreSystem.Menus
{
    internal class CartMenu
    {
        private static CartService _cartService = new();

        public static void Start(int userId, ProductService productService)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("=== Cart Menu ===");
                    Console.WriteLine("1. View Cart");
                    Console.WriteLine("2. Add To Cart");
                    Console.WriteLine("3. Remove From Cart");
                    Console.WriteLine("4. Clear Cart");
                    Console.WriteLine("5. Exit");
                    string key = Console.ReadLine();
                    switch (key)
                    {
                        case "1": _cartService.ViewCart(userId, productService); break;
                        case "2":
                            Console.Write("Product Id: "); int.TryParse(Console.ReadLine(), out var pid);
                            Console.Write("Quantity: "); int.TryParse(Console.ReadLine(), out var qty);
                            _cartService.AddToCart(userId, pid, qty, productService);
                            break;
                        case "3":
                            Console.Write("Product Id: "); int.TryParse(Console.ReadLine(), out var rid);
                            _cartService.RemoveFromCart(userId, rid);
                            break;
                        case "4": _cartService.ClearCart(userId); break;
                        case "5": return;
                        default: Console.WriteLine("Invalid"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        public static List<StoreSystem.Models.CartItem> GetCart(int userId) => _cartService.GetUserCart(userId);
    }
}