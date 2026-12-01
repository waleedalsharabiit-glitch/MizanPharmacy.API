// هذا هو شكل المورد كما هو في قاعدة البيانات الحقيقية
// SupplierID, SupplierName, Phone, Address, Email
// لازم الاسماء تطابق قاعدة البيانات بالضبط

namespace MizanPharmacy.API.DTOs
{
    public class SupplierDto
    {
        // رقم المورد في قاعدة البيانات SupplierID
        public int Id { get; set; }

        // اسم المورد في قاعدة البيانات SupplierName
        public string Name { get; set; } = string.Empty;

        // رقم الجوال Phone
        public string Phone { get; set; } = string.Empty;

        // العنوان Address - عدن، تعز
        public string Address { get; set; } = string.Empty;

        // الايميل Email
        public string Email { get; set; } = string.Empty;
    }
}