namespace StoreSystem.Models
{
    public class Product
    {
        private static int _count = 1;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public Product() => Id = _count++;

        public override string ToString()
        {
            return $"Id={Id}, {Name}, {Category}, Price={Price}, Stock={Stock}";
        }
    }
}