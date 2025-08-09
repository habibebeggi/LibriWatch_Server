using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _genreService;
        private readonly IMapper _mapper;

        public GenresController(IGenreService genreService, IMapper mapper)
        {
            _genreService = genreService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var genres = await _genreService.GetAllAsync();
            var genresDto = _mapper.Map<List<GenreDto>>(genres);
            return Ok(genresDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            if (genre == null) return NotFound();

            var genreDto = _mapper.Map<GenreDto>(genre);
            return Ok(genreDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(GenreDto genreDto)
        {
            var genre = _mapper.Map<Genre>(genreDto);
            await _genreService.AddAsync(genre);
            return CreatedAtAction(nameof(GetById), new { id = genre.Id }, genreDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GenreDto genreDto)
        {
            if (id != genreDto.Id)
                return BadRequest();

            var genre = _mapper.Map<Genre>(genreDto);
            await _genreService.UpdateAsync(genre);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            if (genre == null) return NotFound();

            await _genreService.RemoveAsync(genre);
            return NoContent();
        }
    }
}
