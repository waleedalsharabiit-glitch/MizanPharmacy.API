using Microsoft.AspNetCore.Mvc;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new[] { "أحمد - مورد أدوية", "محمد - مورد مستلزمات", "خالد - مورد أجهزة" });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { Id = id, Name = "مورد تجريبي" });
        }
    }
}