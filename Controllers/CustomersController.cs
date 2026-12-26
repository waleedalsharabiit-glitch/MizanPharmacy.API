using Microsoft.AspNetCore.Mvc;
using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Services;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController:ControllerBase
    {
        private readonly CustomerService _servic;
        public CustomersController(CustomerService services)
        {
            _servic=services;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> Get_All_Customers()
        {
           var response=await _servic.Get_All_Customers();
           if(!response.IsSuccess)
           return NotFound(response.ErrorMessage);

           return Ok(response.Data);

            // return Ok(_servic.Get_All_Customers());
        }



        [HttpPost]
        public async Task<ActionResult<int>> Add_Customer([FromBody]CustomerDto customer)
        {

            var result=await _servic.Add_Customer(customer);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(GetMedicineById),new{id=result.Data},new{Id=result.Data});
        }

            [HttpGet(@"search/{text}")]
        public async Task<ActionResult<List<CustomerDto>>> Search([FromBody]string text)
        {
            var result=await _servic.Search(text);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);
      
            return Ok(result.Data);
        }


        
       [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetMedicineById(int id)
        {
            var result=await _servic.GetCustomerById(id);
            if(!result.IsSuccess)
            return NotFound(result.ErrorMessage);

            return Ok(result.Data);
        }



     

    [HttpGet("{id}")]
    public async Task<ActionResult<bool>> UpdateCustomer(int id,[FromBody]CustomerDto customer)
        {
            var result=await _servic.UpdateCustomer(id,customer);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return Ok(result.Data);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteCustomer(int id)
        {
            var result=await _servic.DeleteCustomer(id);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return Ok(result.Data);
        }



   

    
    }
}