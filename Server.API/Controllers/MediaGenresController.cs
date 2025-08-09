using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaGenresController : ControllerBase
    {
        private readonly IMediaGenreService _mediaGenreService;
        public MediaGenresController(IMediaGenreService mediaGenreService)
        {
            _mediaGenreService = mediaGenreService;
        }

        [HttpGet]   
        public async Task<IActionResult> GetAll()
        {
            var mediaGenres = await _mediaGenreService.GetAllAsync();
            return Ok(mediaGenres);
        }

        [HttpGet("{mediaId}/{genreId}")]
        public async Task<IActionResult> GetByIds(int mediaId, int genreId)
        {
            var mediaGenre = await _mediaGenreService.GetByIdsAsync(mediaId, genreId);
            if(mediaGenre == null) return NotFound();
            return Ok(mediaGenre);
        }


        [HttpPost]
        public async Task<IActionResult> Add(MediaGenreDto mediaGenreDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
           
            var mediaGenre = new MediaGenre
            {
                MediaId = mediaGenreDto.MediaId,
                GenreId = mediaGenreDto.GenreId,
                CreatedDate = DateTime.UtcNow
            };

            await _mediaGenreService.AddAsync(mediaGenre);
            return CreatedAtAction(nameof(GetByIds), 
                new {mediaId = mediaGenre.MediaId, genreId = mediaGenre.GenreId}, mediaGenre);
        }

        [HttpPut("{mediaId}/{genreId}")]
        public async Task<IActionResult> Update(int mediaId, int genreId, MediaGenreDto mediaGenreDto)
        {
            if (mediaId != mediaGenreDto.MediaId || genreId != mediaGenreDto.GenreId) return BadRequest();

            var existingMediaGenre = await _mediaGenreService.GetByIdsAsync(mediaId, genreId);
            if (existingMediaGenre == null) return NotFound();

            existingMediaGenre.UpdatedDate = DateTime.UtcNow;

            await _mediaGenreService.UpdateAsync(existingMediaGenre);
            return NoContent();
        }

        [HttpDelete("{mediaId}/{genreId}")]
        public async Task<IActionResult> Remove(int mediaId, int genreId)
        {
            var mediaGenre = await _mediaGenreService.GetByIdsAsync(mediaId, genreId);
            if(mediaGenre == null) return NotFound();
            
            await _mediaGenreService.RemoveAsync(mediaGenre);
            
            return NoContent();
        }


    }
}
