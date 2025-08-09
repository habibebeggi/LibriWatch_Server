using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Services;
using Server.Service.Services;

namespace Server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesController : ControllerBase
    {
        private readonly ISeriesService _seriesService;
        private readonly IMapper _mapper;
        public SeriesController(ISeriesService seriesService, IMapper mapper)
        {
            _seriesService = seriesService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          var series = await _seriesService.GetAllAsync();
            return Ok(series);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var series = await _seriesService.GetByIdAsync(id);
            if(series == null) return NotFound();

            var seriesDto = _mapper.Map<SeriesDto>(series);
            return Ok(seriesDto);
        }


        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SeriesDto seriesDto)
        {
            var series = _mapper.Map<Series>(seriesDto);
            await _seriesService.AddAsync(series);

            var createdDto = _mapper.Map<SeriesDto>(series);
            return CreatedAtAction(nameof(GetById), new { id = series.Id }, createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SeriesDto seriesDto)
        {
            if (id != seriesDto.Id) return BadRequest();

            var existingSeries = await _seriesService.GetByIdAsync(id);
            if (existingSeries == null) return NotFound();

            _mapper.Map(seriesDto, existingSeries);
            existingSeries.MediaGenres.Clear();

            foreach(var mg in seriesDto.MediaGenres)
            {
                existingSeries.MediaGenres.Add(new MediaGenre
                {
                    MediaId = existingSeries.Id,
                    GenreId = mg.GenreId,
                    CreatedDate = DateTime.UtcNow
                });
            }

            await _seriesService.UpdateAsync(existingSeries);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id) 
        {
            var series = await _seriesService.GetByIdAsync(id);
            if(series == null) return NotFound();
            await _seriesService.RemoveAsync(series);
            return NoContent();
        }
    }
}
