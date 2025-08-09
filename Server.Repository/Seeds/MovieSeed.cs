using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Core.Entities;
using Server.Core.Enums;
using System;

namespace Server.Repository.Seeds
{
    public class MovieSeed : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Inception",
                    MediaType = MediaType.Movie,
                   PublishYear= 2014,
                    // Diğer Movie alanları varsa ekleyebilirsin
                },
                new Movie
                {
                    Id = 2,
                    Title = "Interstellar",
                    MediaType = MediaType.Movie,
                    PublishYear = 2011,
                }
            );
        }
    }
}
