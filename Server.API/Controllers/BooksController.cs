using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
             var bookItems = await _bookService.GetAllAsync();
            return Ok(bookItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            return Ok(book);
        }


        [HttpPost]
        public async Task<IActionResult> Add(BookDto bookDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (bookDto.GenreId == 0)
                return BadRequest("GenreId geçerli bir değer olmalı.");

            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                PageCount = bookDto.PageCount,
                CoverUrl = bookDto.CoverImageUrl,
                GenreId = bookDto.GenreId   
            };

            await _bookService.AddAsync(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookDto bookDto)
        {
            if (id != bookDto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Önce mevcut book kaydını çek
            var existingBook = await _bookService.GetByIdAsync(id);
            if (existingBook == null)
                return NotFound();

            // Güncellenebilir alanları ayarla
            existingBook.Title = bookDto.Title;
            existingBook.Author = bookDto.Author;
            existingBook.PageCount = bookDto.PageCount;
            existingBook.CoverUrl = bookDto.CoverImageUrl;
            existingBook.GenreId = bookDto.GenreId;

            await _bookService.UpdateAsync(existingBook);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if(book == null) return NotFound();
            await _bookService.RemoveAsync(book);
            return NoContent();
        }
    }
}
