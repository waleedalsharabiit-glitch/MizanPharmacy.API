using Microsoft.AspNetCore.Mvc;
using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Services;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/medicines")]
    public class MedicinesController : ControllerBase
    {
        private readonly MedicineService _service;
        public MedicinesController(MedicineService service)
        {
            _service=service;
        }

        [HttpGet]
        public async Task<ActionResult<List<MedicineDto>>> Get_All_Medicines()
        {
           var result = await _service.Get_ALL_Medicines();
           return Ok(result.Data);
            // return Ok(await _service.Get_ALL_Medicines());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicineDto>> Get_Medicine_By_Id(int id)
        {
            var resp = await _service.GetMedicineById(id);
if(!resp.IsSuccess)
    return NotFound(resp.ErrorMessage);
return Ok(resp.Data);
            // return _service.Get_Medicine_By_Id(id);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update_Medicine(int id,MedicineDto medicine)
        {
            if(!ModelState.IsValid)
            return BadRequest("the data is invalid");
            var apdated=await _service.Update_Medicine(id,medicine);
            if(!apdated.IsSuccess)
            return BadRequest(apdated.ErrorMessage);
           
            return Ok("تم التعديل");
        }

         [HttpDelete("{id}")]
         public async Task<ActionResult> Delete(int id)
        {
           var result=await _service.Delete(id);
           if(!result.IsSuccess)
           return NotFound(result.ErrorMessage);

           return Ok("تم الحذف ");
        }
        
        [HttpGet("search/{text}")]
        public async Task<ActionResult<List<MedicineDto>>> Search(string text)
        {
            var result=await _service.Search(text);
            if(!result.IsSuccess)
             return BadRequest(result.ErrorMessage);
             
             return Ok(result.Data);

        }

        [HttpPost]
        public async Task<ActionResult<int>> ADD_MEDICINES([FromBody] MedicineDto medicine)
        {
            var result=await _service.AddMedicine(medicine);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(Get_Medicine_By_Id), new { id = result.Data }, new { Id = result.Data });

        } 

    }
}