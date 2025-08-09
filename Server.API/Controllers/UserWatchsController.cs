using Microsoft.AspNetCore.Mvc;
using Server.Core.Entities;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/controller")]
    [ApiController]
    public class UserWatchsController : ControllerBase
    {
       private readonly IUserWatchService _userWatchService;
        public UserWatchsController(IUserWatchService userWatchService)
        {
            _userWatchService = userWatchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userWatches = await _userWatchService.GetAllAsync();
            return Ok(userWatches);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userWatch = await _userWatchService.GetByIdAsync(id);
            if(userWatch == null) return NotFound();
            return Ok(userWatch);
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserWatch userWatch)
        {
            await _userWatchService.AddAsync(userWatch);
            return CreatedAtAction(nameof(GetById), new { id = userWatch.Id }, userWatch);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserWatch userWatch)
        {
            if(id != userWatch.Id) return BadRequest();
            await _userWatchService.UpdateAsync(userWatch);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var userWatch = await _userWatchService.GetByIdAsync(id);
            if(userWatch == null) return NotFound();

            await _userWatchService.RemoveAsync(userWatch);
            return NoContent();
        }
    }
}
