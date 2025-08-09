using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Server.Core.DTOs;
using Server.Core.Entities;
using Server.Core.Services;
using Server.Service.Services;

namespace Server.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediasController : ControllerBase
    {
       private readonly IMediaService _mediaService;
        private readonly IMapper _mapper;

        public MediasController(IMediaService mediaService, IMapper mapper)
        {
            _mediaService = mediaService;
            _mapper = mapper;
        }

        private List<MediaDto> MapToDtoList(IEnumerable<Media> medias) =>
          _mapper.Map<List<MediaDto>>(medias);


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var mediaItems = await _mediaService.GetAllAsync();
            return Ok(MapToDtoList(mediaItems));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var mediaItem = await _mediaService.GetByIdAsync(id);
            if(mediaItem == null) return NotFound();

            var mediaDto = _mapper.Map<MediaDto>(mediaItem);
            return Ok(mediaDto);
        }

        [HttpGet("bygenre/{genreId}")]
        public async Task<IActionResult> GetByGenre(int genreId)
        {
            var mediaItems = await _mediaService.GetMoviesAndSeriesByGenreAsync(genreId);
            return Ok(MapToDtoList(mediaItems));
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MediaDto mediaDto)
        {
            var media = _mapper.Map<Media>(mediaDto);
            await _mediaService.AddAsync(media);
            var createdDto = _mapper.Map<MediaDto>(media);
            return CreatedAtAction(nameof(GetById), new { id = media.Id }, createdDto); 

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MediaDto mediaDto)
        {
           if(id != mediaDto.Id) return BadRequest();

           var existingMedia = await _mediaService.GetByIdAsync(id);
            if (existingMedia == null) return NotFound();

            _mapper.Map(mediaDto, existingMedia);
            await _mediaService.UpdateAsync(existingMedia);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var media = await _mediaService.GetByIdAsync(id);
            if (media == null) return NotFound();

            await _mediaService.RemoveAsync(media);
            return NoContent();
        }
    }
}
