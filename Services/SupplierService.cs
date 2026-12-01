// هذا الملف هو Service
// وظيفته: منطق العمل Business Logic
// هو الوسيط بين Controller و Repository
// مثال: لو أردنا نمنع إضافة مورد بدون اسم، أو نتحقق من رقم الجوال
// هذا التحقق يكون هنا، مو في Controller ولا في Repository
// الـ Controller يطلب من Service، والـ Service يطلب من Repository

using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Repositories;

namespace MizanPharmacy.API.Services
{
    public class SupplierService
    {
        // نحتفظ بنسخة من Repository عشان نستخدمه
        private readonly SupplierRepository _repository;

        // هذا هو Constructor
        // أول ما ينبني الـ Service، نعطيه Repository جاهز
        public SupplierService(SupplierRepository repository)
        {
            _repository = repository;
        }

        // دالة تجلب كل الموردين
        // الـ Controller بيطلبها من هنا
        public List<SupplierDto> GetAll()
        {
            // هنا ممكن نضيف منطق عمل
            // مثال: لو المورد ما عنده اسم، لا ترسله
            return _repository.GetAll();
        }

        // دالة تجلب مورد واحد
        public SupplierDto? GetById(int id)
        {
            // نطلب من Repository يجيب المورد
            return _repository.GetById(id);
        }
    }
}