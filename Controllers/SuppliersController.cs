// هذا الملف هو Controller
// وظيفته الوحيدة: استقبال الطلب من المتصفح أو الجوال وإرجاع الجواب
// هو مثل موظف الاستقبال في الصيدلية، ما يسوي الشغل بنفسه
// يستقبل الطلب، يعطيه للـ Service، ويرجع النتيجة للمستخدم
// ممنوع نكتب هنا كود SQL أو منطق عمل، فقط استقبال وإرسال

// Controller - هو اللي يستقبل طلبات المتصفح
// كل دالة هنا = رابط API واحد

using Microsoft.AspNetCore.Mvc;
using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Services;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : ControllerBase
    {
        private readonly SupplierService _service;

        public SuppliersController(SupplierService service)
        {
            _service = service;
        }

        // GET api/suppliers - جلب الكل
        [HttpGet]
        public ActionResult<List<SupplierDto>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET api/suppliers/search?searchText=أمل - البحث
        // لازم تكون قبل GetById عشان ما يفهمها انها id
        [HttpGet("search")]
        public ActionResult<List<SupplierDto>> Search([FromQuery] string searchText)
        {
            // لو البحث فاضي، رجع الكل
            if (string.IsNullOrWhiteSpace(searchText))
                return Ok(_service.GetAll());

            return Ok(_service.Search(searchText));
        }

        // GET api/suppliers/1 - جلب واحد
        [HttpGet("{id}")]
        public ActionResult<SupplierDto> GetById(int id)
        {
            var supplier = _service.GetById(id);
            if (supplier == null)
                return NotFound("المورد غير موجود");
            return Ok(supplier);
        }

        // POST api/suppliers - إضافة مورد جديد
        [HttpPost]
        public ActionResult<SupplierDto> Create([FromBody] SupplierDto supplier)
        {
            // نضيف في القاعدة وناخذ الرقم الجديد
            int newId = _service.Add(supplier);
            supplier.Id = newId;

            // 201 Created = تم الإنشاء بنجاح
            // ونرجع رابط المورد الجديد
            return CreatedAtAction(nameof(GetById), new { id = newId }, supplier);
        }

        // PUT api/suppliers/1 - تعديل مورد
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] SupplierDto supplier)
        {
            bool updated = _service.Update(id, supplier);
            if (!updated)
                return NotFound("المورد غير موجود");

            return NoContent(); // 204 = تعدل بنجاح بدون ما نرجع بيانات
        }

        // DELETE api/suppliers/1 - حذف مورد
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool deleted = _service.Delete(id);
            if (!deleted)
                return NotFound("المورد غير موجود");

            return NoContent(); // 204 = انحذف بنجاح
        }

        
    }
}