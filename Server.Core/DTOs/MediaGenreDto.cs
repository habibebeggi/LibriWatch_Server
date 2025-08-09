using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.DTOs
{
    public class MediaGenreDto : BaseDto
    {
        public int MediaId { get;  }
        public int GenreId { get; set; }
        
    }

}
