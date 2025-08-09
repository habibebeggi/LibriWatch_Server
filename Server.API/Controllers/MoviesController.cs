using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;

        public MoviesController(IMovieService movieService, IMapper mapper)
        {
            _movieService = movieService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          var movies = await _movieService.GetAllAsync();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null) return NotFound();

            var movieDto = _mapper.Map<MovieDto>(movie);
            return Ok(movieDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MovieDto movieDto)
        {
            var movie = _mapper.Map<Movie>(movieDto);
            await _movieService.AddAsync(movie);
            var createdDto = _mapper.Map<MovieDto>(movie);
            return CreatedAtAction(nameof(GetById), new { id=movie.Id}, createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MovieDto movieDto)
        {
            if (id != movieDto.Id)
                return BadRequest();

            var existingMovie = await _movieService.GetByIdAsync(id);
            if (existingMovie == null)
                return NotFound();

            _mapper.Map(movieDto, existingMovie);

            existingMovie.MediaGenres.Clear();
            
            foreach (var mg in movieDto.MediaGenres)
            {
                existingMovie.MediaGenres.Add(new MediaGenre
                {
                    MediaId = existingMovie.Id,
                    GenreId = mg.GenreId,
                    CreatedDate = DateTime.Now
                });
            }

            await _movieService.UpdateAsync(existingMovie);

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if(movie == null) return NotFound();
            await _movieService.RemoveAsync(movie);
            return NoContent();
        }
    }
}
