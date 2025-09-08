namespace ST10444275_part1.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public DateTime ClaimDate { get; set; }
        public double HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount => (decimal)HoursWorked * HourlyRate;
        public string Status { get; set; } // Pending, Approved, Rejected
        public string Notes { get; set; }
        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; }
    }
}