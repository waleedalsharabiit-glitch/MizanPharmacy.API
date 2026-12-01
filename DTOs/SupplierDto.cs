// هذا الملف هو DTO
// DTO = Data Transfer Object
// وظيفته: هو شكل البيانات اللي نرسلها للمستخدم فقط
// ليش ما نرسل جدول قاعدة البيانات مباشرة؟
// لأن جدول قاعدة البيانات فيه أسرار مثل كلمة السر أو الرصيد الداخلي
// الـ DTO يخفي الأسرار ويظهر فقط اللي يحتاجه المستخدم

namespace MizanPharmacy.API.DTOs
{
    public class SupplierDto
    {
        // رقم المورد - يظهر للمستخدم
        public int Id { get; set; }

        // اسم المورد - يظهر للمستخدم
        public string Name { get; set; } = string.Empty;

        // رقم جوال المورد - يظهر للمستخدم
        public string Phone { get; set; } = string.Empty;
    }
}