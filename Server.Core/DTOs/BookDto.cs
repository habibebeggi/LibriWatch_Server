using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.DTOs
{
    public class BookDto: BaseDto
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int PageCount { get; set; }
      //  public string CoverImageUrl { get; set; }

        [Required(ErrorMessage = "GenreId zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "GenreId 0 veya negatif olamaz.")]
        public int GenreId { get; set; }

    }
}
