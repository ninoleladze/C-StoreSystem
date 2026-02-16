using System.Text.Json;
using StoreSystem.Models;

namespace StoreSystem.Services
{
    internal class OrderService
    {
        private List<Order> orders = new();
        private string path = "Orders.json";

        public void LoadOrders()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<Order>>(json);
                if (data != null) orders = data;
            }
        }

        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                Console.WriteLine("Error: Could not save orders.");
            }
        }

        public void Checkout(int userId, List<CartItem> cartItems, ProductService productService)
        {
            if (!cartItems.Any())
                throw new Exception("Cart empty.");

            var user = UserService.CurrentUser;
            if (user == null || user.Id != userId)
                throw new Exception("User not logged in.");

            double total = 0;
            foreach (var item in cartItems)
            {
                var product = productService.GetById(item.ProductId);
                if (product == null)
                    throw new Exception($"Product {item.ProductId} not found.");
                if (product.Stock < item.Quantity)
                    throw new Exception($"Insufficient stock for {product.Name}.");
                total += product.Price * item.Quantity;
            }

            if (user.Balance < total)
                throw new Exception($"Insufficient balance. Need {total:F2}, have {user.Balance:F2}.");

            user.Balance -= total;
            foreach (var item in cartItems)
            {
                var product = productService.GetById(item.ProductId);
                if (product != null) product.Stock -= item.Quantity;
            }

            var order = new Order { UserId = userId, Total = total };
            orders.Add(order);
            SaveData();

            Console.WriteLine($"Checkout successful. Order #{order.Id} total {order.Total:F2}.");
        }

        public int GetOrderCount(int userId)
        {
            return orders.Count(o => o.UserId == userId);
        }

        public void ViewOrders(int userId)
        {
            var list = orders.Where(o => o.UserId == userId).ToList();
            if (!list.Any())
                throw new Exception("No orders found.");

            Console.WriteLine("=== Orders ===");
            foreach (var o in list) Console.WriteLine(o);
        }
    }
}