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
        public async Task<ActionResult<List<SupplierDto>>> GetAll()
        {
           var result=await _service.GetAll();
           if(!result.IsSuccess)
           return NotFound(result.ErrorMessage);

           return Ok(result.Data);


        }

        // GET api/suppliers/search?searchText=أمل - البحث
        // لازم تكون قبل GetById عشان ما يفهمها انها id
        [HttpGet("search/{text}")]
        public async Task<ActionResult<List<SupplierDto>>> Search(string searchText)
        {

                var result=await _service.Search(searchText);
                if(!result.IsSuccess)
                return BadRequest(result.ErrorMessage);


                return Ok(result.Data);
        }

        // GET api/suppliers/1 - جلب واحد
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDto>> GetById(int id)
        {
            var supplier =await _service.GetById(id);
            if (!supplier.IsSuccess)
                return NotFound(supplier.ErrorMessage);

            return Ok(supplier.Data);
        }

        // POST api/suppliers - إضافة مورد جديد
        [HttpPost]
        public async Task<ActionResult<SupplierDto>> Create([FromBody] SupplierDto supplier)
        {
            // نضيف في القاعدة وناخذ الرقم الجديد
            var  result =await _service.Add(supplier);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            // 201 Created = تم الإنشاء بنجاح
            // ونرجع رابط المورد الجديد
            return CreatedAtAction(nameof(GetById), new { id = result.Data }, supplier);
        }

        // PUT api/suppliers/1 - تعديل مورد
        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] SupplierDto supplier)
        {
            var updated =await _service.Update(id, supplier);
            if (!updated.IsSuccess)
                return BadRequest(updated.ErrorMessage);

            return Ok(updated.Data); // 204 = تعدل بنجاح بدون ما نرجع بيانات
        }

        // DELETE api/suppliers/1 - حذف مورد
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var deleted =await _service.Delete(id);
            if (!deleted.IsSuccess)
                return BadRequest(deleted.ErrorMessage);

            return Ok(deleted.Data); // 204 = انحذف بنجاح
        }

        
    }
}