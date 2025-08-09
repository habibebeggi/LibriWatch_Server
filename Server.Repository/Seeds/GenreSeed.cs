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
    public class GenreSeed : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.HasData(
             new Genre { Id = 1, Name = "Bilim Kurgu" },
             new Genre { Id = 2, Name = "Suç" },
             new Genre { Id = 3, Name = "Aşk" },
             new Genre { Id = 4, Name = "Tarih" },
             new Genre { Id = 5, Name = "Biyografi" }
         );
        }
    }
}
