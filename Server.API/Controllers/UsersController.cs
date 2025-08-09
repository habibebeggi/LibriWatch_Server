using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs.Authentication;
using Server.Core.Entities;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
       private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Add(User user)
        {
            await _userService.AddAsync(user);
            return CreatedAtAction(nameof(GetById),new { id = user.Id}, user);
        }

        [HttpPost("hashpassword")]
        public IActionResult HashPassword([FromBody] PasswordHashRequestDto request)
        {
            var hash = _userService.GeneratePasswordHash(request.FirstName, request.Password);
            return Ok(hash);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            if (id != user.Id) return BadRequest();
            await _userService.UpdateAsync(user);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if(user == null) return NotFound();
            await _userService.RemoveAsync(user);
            return NoContent();
        }
    }
}
