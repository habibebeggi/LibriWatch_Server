using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Enums;

namespace Server.Core.DTOs
{
    public class MediaDto: BaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public DateTime PublishDate { get; set; }
        public MediaType MediaType { get; set; }
        public List<MediaGenreDto> MediaGenres { get; set; } = new List<MediaGenreDto>();

    }
}
