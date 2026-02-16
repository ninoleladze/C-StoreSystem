using System.Text.Json;
using StoreSystem.Models;

namespace StoreSystem.Services
{
    internal class UserService
    {
        private static List<User> users = new();
        private static string path = "Users.json";
        public static User? CurrentUser = null;

        public static void SeedAdmin()
        {
            LoadUsers();
            if (!users.Any(u => u.Username == "admin"))
            {
                users.Add(new User
                {
                    Username = "admin",
                    Password = "Admin@123",
                    Balance = 1000,
                    IsAdmin = true
                });
                SaveData();
            }
        }

        public void Register()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("Username required.");
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Duplicate username.");

            Console.Write("Password: ");
            string password = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password required.");

            users.Add(new User { Username = username, Password = password, Balance = 0 });
            SaveData();
            Console.WriteLine("Registered successfully.");
        }

        public void Login()
        {
            if (CurrentUser != null)
                throw new Exception($"Already logged in as {CurrentUser.Username}.");

            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
                throw new Exception("Invalid credentials.");

            CurrentUser = user;
            Console.WriteLine($"Login successful. Welcome {user.Username}!");
        }

        public void Logout()
        {
            if (CurrentUser == null)
                throw new Exception("No user logged in.");
            CurrentUser = null;
            Console.WriteLine("Logged out.");
        }

        public void AddBalance(int userId, double amount)
        {
            if (amount <= 0)
                throw new Exception("Amount must be positive.");
            var user = users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                throw new Exception("User not found.");
            user.Balance += amount;
            SaveData();
            Console.WriteLine($"Balance updated. New balance: {user.Balance:F2}");
        }

        public void ViewProfile(int userId, int orderCount)
        {
            var user = users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                throw new Exception("User not found.");

            Console.WriteLine("=== Profile ===");
            Console.WriteLine($"Id: {user.Id}");
            Console.WriteLine($"Username: {user.Username}");
            Console.WriteLine($"Balance: {user.Balance:F2}");
            Console.WriteLine($"Admin: {user.IsAdmin}");
            Console.WriteLine($"Orders: {orderCount}");
        }

        public static void LoadUsers()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<User>>(json);
                if (data != null) users = data;
            }
        }

        private static void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                Console.WriteLine("Error: Could not save users.");
            }
        }
    }
}