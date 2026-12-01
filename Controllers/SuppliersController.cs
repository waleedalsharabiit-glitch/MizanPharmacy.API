// هذا الملف هو Controller
// وظيفته الوحيدة: استقبال الطلب من المتصفح أو الجوال وإرجاع الجواب
// هو مثل موظف الاستقبال في الصيدلية، ما يسوي الشغل بنفسه
// يستقبل الطلب، يعطيه للـ Service، ويرجع النتيجة للمستخدم
// ممنوع نكتب هنا كود SQL أو منطق عمل، فقط استقبال وإرسال

using Microsoft.AspNetCore.Mvc;
using MizanPharmacy.API.Services;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        // نحتفظ بنسخة من Service
        private readonly SupplierService _service;

        // Constructor - أول ما يجي طلب، يعطينا Service جاهز
        public SuppliersController(SupplierService service)
        {
            _service = service;
        }

        // GET api/suppliers
        // يجلب كل الموردين
        [HttpGet]
        public IActionResult GetAll()
        {
            // نطلب من Service يجيب كل الموردين
            var suppliers = _service.GetAll();
            // نرجعهم للمستخدم على شكل JSON مع كود 200 OK
            return Ok(suppliers);
        }

        // GET api/suppliers/1
        // يجلب مورد واحد برقمه
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var supplier = _service.GetById(id);

            // لو ما لقينا المورد، نرجع 404 Not Found
            if (supplier == null)
                return NotFound("المورد غير موجود");

            return Ok(supplier);
        }
    }
}