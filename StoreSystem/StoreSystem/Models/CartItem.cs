namespace StoreSystem.Models
{
    public class CartItem
    {
        private static int _count = 1;
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public CartItem() => Id = _count++;

        public override string ToString()
        {
            return $"CartItem Id={Id}, User={UserId}, Product={ProductId}, Qty={Quantity}";
        }
    }
}