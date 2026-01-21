namespace Review_7_Web_API.Models.Entities
{
    public class Policy
    {
        public int PolicyId {get; set;}
        public required string PolicyNumber { get; set;}
        public decimal PremiumAmount {  get; set;}
        public DateTime? StartDate {  get; set;}
        public DateTime? EndDate { get; set;}
        public required string Status { get; set; }
        public required ICollection<PremiumPayments> Payments { get; set; }
    }
}
