using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Server.Core.Entities;

namespace Server.Repository.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            // Foreign Key constraint enforcement burada çalışsın
            if (Database.IsSqlite())
            {
                Database.OpenConnection();
                Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");
            }
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Media> Medias { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserBook> UserBooks { get; set; }
        public DbSet<UserWatch> UserWatches { get; set; }
        public DbSet<MediaGenre> MediaGenres { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var item in ChangeTracker.Entries())
            {
                if (item.Entity is BaseEntity entityReference)
                {
                    switch (item.State)
                    {
                        case EntityState.Modified:
                            entityReference.UpdatedDate = DateTime.Now;
                            break;
                        case EntityState.Added:
                            entityReference.CreatedDate = DateTime.Now;
                            break;
                    }
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            foreach (var item in ChangeTracker.Entries())
            {
                if (item.Entity is BaseEntity entityReference)
                {
                    switch (item.State)
                    {
                        case EntityState.Modified:
                            entityReference.UpdatedDate = DateTime.Now;
                            break;
                        case EntityState.Added:
                            entityReference.CreatedDate = DateTime.Now;
                            entityReference.UpdatedDate = DateTime.Now;
                            break;
                        case EntityState.Deleted:
                            entityReference.UpdatedDate = DateTime.Now;
                            break;
                    }
                }
            }
            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
