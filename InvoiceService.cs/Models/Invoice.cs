namespace InvoiceService.cs.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int BookingId { get; set; }
        public int ServiceTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }

    }
}
