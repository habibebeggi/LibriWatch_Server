using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.Entities
{
    public class MediaGenre: BaseEntity
    {
        public int MediaId { get; set; }
        public Media Media { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}
