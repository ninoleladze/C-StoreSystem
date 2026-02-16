using StoreSystem.Models;
using StoreSystem.Services;

namespace StoreSystem.Menus
{
    internal class ProductMenu
    {
        private static ProductService _productService = new();

        public static void Start()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("=== Product Menu ===");
                    Console.WriteLine("1. View Products");
                    Console.WriteLine("2. Search Product");
                    Console.WriteLine("3. Add Product (Admin)");
                    Console.WriteLine("4. Update Product (Admin)");
                    Console.WriteLine("5. Remove Product (Admin)");
                    Console.WriteLine("6. Exit");
                    string key = Console.ReadLine();
                    switch (key)
                    {
                        case "1": _productService.ViewProducts(); break;
                        case "2":
                            Console.Write("Query: "); var q = Console.ReadLine();
                            _productService.SearchProduct(q ?? "");
                            break;
                        case "3":
                            EnsureAdmin();
                            var p = new Product();
                            Console.Write("Name: "); p.Name = Console.ReadLine();
                            Console.Write("Category: "); p.Category = Console.ReadLine();
                            Console.Write("Description: "); p.Description = Console.ReadLine();
                            Console.Write("Price: "); double.TryParse(Console.ReadLine(), out var price); p.Price = price;
                            Console.Write("Stock: "); int.TryParse(Console.ReadLine(), out var stock); p.Stock = stock;
                            _productService.AddProduct(p);
                            break;
                        case "4":
                            EnsureAdmin();
                            Console.Write("Product Id to update: "); int.TryParse(Console.ReadLine(), out var uid);
                            var upd = new Product { Id = uid };
                            Console.Write("New Name: "); upd.Name = Console.ReadLine();
                            Console.Write("New Category: "); upd.Category = Console.ReadLine();
                            Console.Write("New Description: "); upd.Description = Console.ReadLine();
                            Console.Write("New Price: "); double.TryParse(Console.ReadLine(), out var uprice); upd.Price = uprice;
                            Console.Write("New Stock: "); int.TryParse(Console.ReadLine(), out var ustock); upd.Stock = ustock;
                            _productService.UpdateProduct(upd);
                            break;
                        case "5":
                            EnsureAdmin();
                            Console.Write("Product Id to remove: "); int.TryParse(Console.ReadLine(), out var rid);
                            _productService.RemoveProduct(rid);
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

        private static void EnsureAdmin()
        {
            if (UserService.CurrentUser == null || !UserService.CurrentUser.IsAdmin)
                throw new Exception("Admin only.");
        }

        public static ProductService GetService() => _productService;
    }
}