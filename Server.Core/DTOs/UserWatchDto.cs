using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Enums;

namespace Server.Core.DTOs
{
    public class UserWatchDto: BaseDto
    {
        public int UserId { get; set; }
        public string Status { get; set; }
        public DateTime? WatchDate { get; set; }

        public MediaType MediaType { get; set; }
        public MovieDto Movie { get; set; }
        public SeriesDto Series { get; set; }
    }
}
