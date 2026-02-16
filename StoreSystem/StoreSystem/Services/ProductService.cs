using System.Text.Json;
using StoreSystem.Models;

namespace StoreSystem.Services
{
    internal class ProductService
    {
        private List<Product> products = new();
        private string path = "Products.json";

        public void LoadProducts()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<Product>>(json);
                if (data != null) products = data;
            }
        }

        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                Console.WriteLine("Error: Could not save products.");
            }
        }

        public void ViewProducts()
        {
            if (!products.Any())
                throw new Exception("No products available.");
            Console.WriteLine("=== Products ===");
            foreach (var p in products) Console.WriteLine(p);
        }

        public void SearchProduct(string query)
        {
            var found = products.Where(p =>
                p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!found.Any())
                throw new Exception("No products found.");

            Console.WriteLine("=== Search Results ===");
            foreach (var p in found) Console.WriteLine(p);
        }

        public void AddProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("Product name required.");

            products.Add(product);
            SaveData();
            Console.WriteLine("Product added.");
        }

        public void UpdateProduct(Product product)
        {
            var existing = products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
                throw new Exception("Product not found.");

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;

            SaveData();
            Console.WriteLine("Product updated.");
        }

        public void RemoveProduct(int productId)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                throw new Exception("Product not found.");

            products.Remove(product);
            SaveData();
            Console.WriteLine("Product removed.");
        }

        public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);
    }
}