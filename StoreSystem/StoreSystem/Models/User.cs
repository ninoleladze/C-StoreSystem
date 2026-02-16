namespace StoreSystem.Models
{
    public class User
    {
        private static int _count = 1;
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public double Balance { get; set; }
        public bool IsAdmin { get; set; }

        public User() => Id = _count++;

        public override string ToString()
        {
            return $"Id={Id}, Username={Username}, Balance={Balance}, Admin={IsAdmin}";
        }
    }
}