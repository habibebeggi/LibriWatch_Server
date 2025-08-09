using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Core.Entities;

namespace Server.Repository.Configurations
{
    public class MediaGenreConfiguration : IEntityTypeConfiguration<MediaGenre>
    {
        public void Configure(EntityTypeBuilder<MediaGenre> builder)
        {
            builder.HasKey(x=> new {x.MediaId, x.GenreId});
            
            builder.HasOne(x => x.Media)
                .WithMany(x => x.MediaGenres)
                .HasForeignKey(x => x.MediaId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x=>x.Genre)
                .WithMany(x=>x.MediaGenres)
                .HasForeignKey(x=>x.GenreId)
                  .OnDelete(DeleteBehavior.Cascade); ;

            builder.ToTable("MediaGenres");
        }
    }
}
