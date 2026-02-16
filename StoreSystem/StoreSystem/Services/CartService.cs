using System.Text.Json;
using StoreSystem.Models;

namespace StoreSystem.Services
{
    internal class CartService
    {
        private List<CartItem> cart = new();
        private string path = "Cart.json";

        public void LoadCart()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<CartItem>>(json);
                if (data != null) cart = data;
            }
        }

        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(cart, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                Console.WriteLine("Error: Could not save cart.");
            }
        }

        public void AddToCart(int userId, int productId, int quantity, ProductService productService)
        {
            if (UserService.CurrentUser == null || UserService.CurrentUser.Id != userId)
                throw new Exception("Login first.");

            if (quantity <= 0)
                throw new Exception("Quantity must be positive.");

            var product = productService.GetById(productId);
            if (product == null)
                throw new Exception("Product not found.");

            if (product.Stock < quantity)
                throw new Exception("Insufficient stock.");

            cart.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = quantity });
            SaveData();
            Console.WriteLine("Added to cart.");
        }

        public void ViewCart(int userId, ProductService productService)
        {
            var items = cart.Where(c => c.UserId == userId).ToList();
            if (!items.Any())
                throw new Exception("Cart empty.");

            double total = 0;
            foreach (var i in items)
            {
                var p = productService.GetById(i.ProductId);
                if (p == null) throw new Exception($"Product {i.ProductId} not found.");
                double lineTotal = p.Price * i.Quantity;
                total += lineTotal;
                Console.WriteLine($"{p.Name} x{i.Quantity} = {lineTotal:F2}");
            }
            Console.WriteLine($"Total: {total:F2}");
        }

        public void RemoveFromCart(int userId, int productId)
        {
            var removed = cart.RemoveAll(c => c.UserId == userId && c.ProductId == productId);
            if (removed == 0)
                throw new Exception("Item not in cart.");
            SaveData();
            Console.WriteLine("Item removed.");
        }

        public void ClearCart(int userId)
        {
            cart.RemoveAll(c => c.UserId == userId);
            SaveData();
            Console.WriteLine("Cart cleared.");
        }

        public List<CartItem> GetUserCart(int userId) => cart.Where(c => c.UserId == userId).ToList();
    }
}