namespace ST10444275_part1.Models
{
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string UserRole { get; set; } // "Lecturer", "Coordinator", "Manager"
    }
}
