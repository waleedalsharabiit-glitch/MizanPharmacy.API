using Microsoft.AspNetCore.Mvc;
using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Services;

namespace MizanPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _service;
        public UsersController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var result = await _service.GetAllUsers();
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            var result = await _service.GetUserById(id);
            if (!result.IsSuccess)
                return NotFound(result.ErrorMessage);
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult<int>> AddUser([FromBody] UserDto user)
        {
            var result = await _service.AddUser(user);
            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(GetUserById), new { id = result.Data }, new { Id = result.Data });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(int id, [FromBody] UserDto user)
        {
            if (!ModelState.IsValid)
                return BadRequest("البيانات غير صحيحة");

            var result = await _service.UpdateUser(id, user);
            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessage);

            return Ok("تم التعديل");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var result = await _service.DeleteUser(id);
            if (!result.IsSuccess)
                return NotFound(result.ErrorMessage);

            return Ok("تم الحذف");
        }
        [HttpGet("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody]LoginDto login)
        {
            var result=await _service.Login(login);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return Ok(result.Data);
        }


        [HttpPost("register")]
        public async Task<ActionResult<int>> Register([FromBody]RegisterDto register)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            
            var result=await _service.Register(register);
            if(!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(GetUserById),new{id=result.Data},new{Id=result.Data});

        }

    }
}