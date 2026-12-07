namespace YummyGo.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; } = 1;
        
    }
}
