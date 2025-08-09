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
    public class UserWatchConfiguration : IEntityTypeConfiguration<UserWatch>
    {
        public void Configure(EntityTypeBuilder<UserWatch> builder)
        {
           builder.HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserWatches)
                .HasForeignKey(x => x.Id);

            builder.HasOne(x=>x.Media)
                .WithMany()
                .HasForeignKey(x=>x.MediaId);

            builder.ToTable("UserWatches");
        }
    }
}
