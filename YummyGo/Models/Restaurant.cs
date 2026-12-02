namespace YummyGo.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Cuisine { get; set; } = "";
        public string Address { get; set; } = "";
        public string? ImageUrl { get; set; }
        public double Rating { get; set; }
        public int DeliveryTimeMins { get; set; }
        public bool IsApproved { get; set; } = false;
        public int OwnerId { get; set; }


    }
}
