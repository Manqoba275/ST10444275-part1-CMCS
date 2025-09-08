namespace ST10444275_part1.Models
{
    public class Approver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // Coordinator, Manager
    }
}