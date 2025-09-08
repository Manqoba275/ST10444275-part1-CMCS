namespace ST10444275_part1.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; }
        public int ClaimId { get; set; }
    }
}