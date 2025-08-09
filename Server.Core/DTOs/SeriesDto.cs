using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.DTOs
{
    public class SeriesDto: MediaDto
    {
        public int Seasons { get; set; }
        public int Episodes { get; set; }

    }
}
