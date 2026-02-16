namespace StoreSystem.Models
{
    public class Order
    {
        private static int _count = 1000;
        public int Id { get; set; }
        public int UserId { get; set; }
        public double Total { get; set; }

        public Order() => Id = _count++;

        public override string ToString()
        {
            return $"Order Id={Id}, User={UserId}, Total={Total}";
        }
    }
}