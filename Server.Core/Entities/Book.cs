using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.Entities
{
    public class Book: BaseEntity
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int PageCount { get; set; }
        public string? CoverUrl { get; set; }
        public int PublishDate { get; set; }
        public Genre Genre { get; set; }
        public int GenreId { get; set; }


    }
}
