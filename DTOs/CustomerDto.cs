namespace MizanPharmacy.API.DTOs
{
public class CustomerDto{
   
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int InvoicesCount { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal Balance { get; set; }
        public DateTime? LastInvoiceDate { get; set; }
        public string LastInvoiceNo { get; set; } = "";
  
}
}