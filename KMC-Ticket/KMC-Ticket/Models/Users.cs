namespace KMC_Ticket.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Family { get; set; }
        public string? Email { get; set; }
        public string Password { get; set; }
        public string? Personal_ID { get; set; }
        public DateTime RegisterTime { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsActive { get; set; }
    }
}
