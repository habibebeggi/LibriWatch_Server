using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.DTOs;
using Server.Core.Enums;

namespace Server.Core.Entities
{
    public class UserWatch: BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public int MediaId { get; set; }
        public Media Media { get; set; }

        public string Status { get; set; }
        public DateTime? WatchDate { get; set; }
    }
}
