namespace YummyGo.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string MobileNumber { get; set; } = "";
        public string Role { get; set; } = "Customer";

    }
}
