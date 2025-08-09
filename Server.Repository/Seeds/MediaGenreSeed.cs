using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Core.Entities;

namespace Server.Repository.Seeds
{
    public class MediaGenreSeed : IEntityTypeConfiguration<MediaGenre>
    {
        public void Configure(EntityTypeBuilder<MediaGenre> builder)
        {
            builder.HasData(
             new MediaGenre {Id=1, MediaId = 1, GenreId = 1 }, // Inception → Bilim Kurgu
             new MediaGenre {Id=2, MediaId = 2, GenreId = 2 }, // Godfather → Suç
             new MediaGenre {Id=3, MediaId = 3, GenreId = 1 }, // Breaking Bad → Bilim Kurgu
             new MediaGenre { Id=4, MediaId = 3, GenreId = 2 }  // Breaking Bad → Suç
         );
        }
    }
}
