using Microsoft.AspNetCore.Mvc;
using Server.Core.Entities;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserBooksController : ControllerBase
    {
        private readonly IUserBookService _userBookService;
        public UserBooksController(IUserBookService userBookService)
        {
            _userBookService = userBookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var userBooks = await _userBookService.GetAllAsync();
            return Ok(userBooks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userBook = await _userBookService.GetByIdAsync(id);
            if(userBook == null) return NotFound();
            return Ok(userBook);
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserBook userBook)
        {
            await _userBookService.AddAsync(userBook);
            return CreatedAtAction(nameof(GetById), new {id=userBook.Id}, userBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserBook userBook)
        {
            if (id != userBook.Id) return BadRequest();
           
            await _userBookService.UpdateAsync(userBook);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var userBook = await _userBookService.GetByIdAsync(id);
            if(userBook == null) return NotFound();

            await _userBookService.RemoveAsync(userBook);
            return NoContent();
        }
    }
}
