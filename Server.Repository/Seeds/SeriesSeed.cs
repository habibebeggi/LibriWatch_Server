using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Core.Entities;
using Server.Core.Enums;
using System;

namespace Server.Repository.Seeds
{
    public class SeriesSeed : IEntityTypeConfiguration<Series>
    {
        public void Configure(EntityTypeBuilder<Series> builder)
        {
            builder.HasData(
                new Series
                {
                    Id = 3,
                    Title = "Breaking Bad",
                    MediaType = MediaType.Series,
                    
                   PublishYear= 2010,
                    // Diğer Series alanları varsa ekleyebilirsin
                },
                new Series
                {
                    Id = 4,
                    Title = "Game of Thrones",
                    MediaType = MediaType.Series,
                    PublishYear =2011,
                }
            );
        }
    }
}
