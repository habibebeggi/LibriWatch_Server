using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Core.Entities;
using Server.Core.Enums;

namespace Server.Repository.Configurations
{
    public class MediaConfiguration : IEntityTypeConfiguration<Media>
    {
        public void Configure(EntityTypeBuilder<Media> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x=> x.Title).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.PublishYear);

            builder.Property(x => x.MediaType).HasConversion<int>();

            builder.HasMany(x => x.MediaGenres)
                      .WithOne(x => x.Media)
                      .HasForeignKey(x => x.MediaId)
                      .OnDelete(DeleteBehavior.Cascade);

          
            builder.ToTable("Medias");
        }
    }
}
