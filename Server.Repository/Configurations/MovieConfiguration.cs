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
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
           builder.Property(x=>x.MediaType)
                .HasConversion(
               v=>v.ToString(), 
               v=>(MediaType)Enum.Parse(typeof(MediaType), v));

            

        }
    }
}
