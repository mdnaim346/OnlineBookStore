namespace OnlineBookStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public int TotalAmount { get; set; }
        public User  User { get; set; }

        public List<OrderItem> OrderItems { get; set; }
    }
}
