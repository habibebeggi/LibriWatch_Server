using Server.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Server.Core.Entities
{
    public class Media: BaseEntity
    {
        public string Title { get; set; }
        public int? PublishYear { get; set; }
        public string? Description { get; set; }
        public MediaType MediaType { get; set; }

        [JsonIgnore]
        public ICollection<MediaGenre> MediaGenres { get; set; }
    }
}
