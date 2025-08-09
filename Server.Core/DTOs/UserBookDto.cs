using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.DTOs
{
    public class UserBookDto: BaseDto
    {
        public int UserId { get; set; }
        public BookDto Book { get; set; }
        public string IsRead { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
    }
}
