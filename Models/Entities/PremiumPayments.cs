namespace Review_7_Web_API.Models.Entities
{
    public class PremiumPayments
    {
        public int PaymentId {  get; set; }
        public int PolicyId { get; set; }
        public decimal Amount {  get; set; }
        public DateTime PaymentDate {  get; set; }
        public required Policy Policy { get; set; }
    }
}
