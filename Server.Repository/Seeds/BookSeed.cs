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
    public class BookSeed : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasData(
               new Book
               {
                   Id = 1,
                   Title = "Sefiller",
                   GenreId = 1, // Örneğin: Roman
                   Author = "A1",

                   CreatedDate = DateTime.UtcNow
               },
               new Book
               {
                   Id = 2,
                   Title = "Nutuk",
                   GenreId = 2, // Örneğin: Tarih,
                   Author = "A1",
                   CreatedDate = DateTime.Now
               },
               new Book
               {
                   Id = 3,
                   Title = "Suç ve Ceza",
                   GenreId = 1,
                   Author = "A1",
                   CreatedDate = DateTime.Now
               },
               new Book
               {
                   Id = 4,
                   Title = "1984",
                   GenreId = 3, // Örneğin: Distopya
                   Author = "A1",
                   CreatedDate = DateTime.Now
               },
               new Book
               {
                   Id = 5,
                   Title = "Hayvan Çiftliği",
                   GenreId = 3,
                   Author = "A1",
                   CreatedDate = DateTime.Now
               });
        }
    }
}
