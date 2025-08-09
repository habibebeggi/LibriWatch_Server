using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.Entities
{
    public class Series: Media
    {
        public int Seasons { get; set; }
        public int Episodes { get; set; }
    }
}
