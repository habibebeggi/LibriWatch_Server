using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using Server.Core.UnitOfWorks;
using Server.Repository.Repositories;
using Server.Repository.UnitOfWorks;
using Server.Service.Services;
using System.Runtime.CompilerServices;

namespace Server.API.Infrastructures
{
    public static class ServiceRegistration
    {
        public static void AddProjectServices(this IServiceCollection services)
        {
            // Generic Repository için kayıtlar
            services.AddScoped<IGenericRepository<Media>, GenericRepository<Media>>();
            services.AddScoped<IGenericRepository<Book>, GenericRepository<Book>>();
            services.AddScoped<IGenericRepository<Movie>, GenericRepository<Movie>>();
            services.AddScoped<IGenericRepository<Series>, GenericRepository<Series>>();
            services.AddScoped<IGenericRepository<User>, GenericRepository<User>>();
            services.AddScoped<IGenericRepository<UserBook>, GenericRepository<UserBook>>();
            services.AddScoped<IGenericRepository<UserWatch>, GenericRepository<UserWatch>>();

            // **Eksik kayıt eklendi**
            services.AddScoped<IGenericRepository<MediaGenre>, GenericRepository<MediaGenre>>();

            services.AddScoped<IGenreRepository, GenreRepository>();

            // Servisler
            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<ISeriesService, SeriesService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserBookService, UserBookService>();
            services.AddScoped<IUserWatchService, UserWatchService>();
            services.AddScoped<IMediaGenreService, MediaGenreService>();

            // UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IMediaGenreRepository, MediaGenreRepository>();
            services.AddScoped<IMediaRepository, MediaRepository>();
            services.AddScoped<IMediaGenreService, MediaGenreService>();
        }

    }


}