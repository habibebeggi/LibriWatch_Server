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
    public class UserBookConfiguration : IEntityTypeConfiguration<UserBook>
    {
        public void Configure(EntityTypeBuilder<UserBook> builder)
        {
            builder.HasKey(x => x.UserId);

            builder.HasOne(x=>x.User)
                .WithMany(x=>x.UserBooks)
                .HasForeignKey(x=>x.UserId);

            builder.HasOne(x=> x.Book)
                .WithMany()
                .HasForeignKey(x=>x.BookId);

            builder.ToTable("UserBooks");
        }
    }
}
