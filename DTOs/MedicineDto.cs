using System.ComponentModel.DataAnnotations;

namespace MizanPharmacy.API.DTOs
{
      public class MedicineDto
    {

        public int MedicineID { get; set; }
        [Required(ErrorMessage ="Name is required")]
        [MinLength(5,ErrorMessage ="the minumum characters of the name is 5")]
        [MaxLength(60,ErrorMessage ="the Maximum character of the name is 60")]
        public string MedicineName { get; set; } = "";
        public string Barcode { get; set; } = "";
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int Quantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MinQuantity { get; set; }
    }

}