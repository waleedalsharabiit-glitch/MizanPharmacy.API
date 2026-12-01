// هذا الملف هو Repository
// وظيفته الوحيدة: التعامل مع قاعدة البيانات فقط
// هو اللي يعمل SELECT و INSERT و UPDATE و DELETE
// ما فيه أي منطق عمل، فقط يجلب البيانات ويحفظها
// ليش نفصله؟ عشان لو غيرنا قاعدة البيانات من SQL Server لـ MySQL
// نغير هذا الملف فقط، وباقي المشروع ما يتأثر

using MizanPharmacy.API.DTOs;

namespace MizanPharmacy.API.Repositories
{
    public class SupplierRepository
    {
        // هذه دالة تجلب كل الموردين
        // الآن البيانات وهمية، بعدين بنستبدلها بـ SQL حقيقي
        public List<SupplierDto> GetAll()
        {
            // هنا بعدين بيكون كود SQL مثل: SELECT Id, Name, Phone FROM Suppliers
            return new List<SupplierDto>
            {
                new SupplierDto { Id = 1, Name = "أحمد - مورد أدوية", Phone = "777123456" },
                new SupplierDto { Id = 2, Name = "محمد - مورد مستلزمات", Phone = "733987654" },
                new SupplierDto { Id = 3, Name = "خالد - مورد أجهزة", Phone = "770111222" }
            };
        }

        // هذه دالة تجلب مورد واحد برقمه
        // نستخدمها لما يضغط المستخدم على مورد معين
        public SupplierDto? GetById(int id)
        {
            // نبحث في القائمة عن المورد اللي رقمه يساوي id
            return GetAll().FirstOrDefault(s => s.Id == id);
        }
    }
}