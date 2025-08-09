using AutoMapper;
using Server.Core.DTOs;
using Server.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Service.Mapping
{
    public class MapProfile: Profile
    {
        public MapProfile()
        {
            CreateMap<Book, BookDto>().ReverseMap();
            CreateMap<Genre, GenreDto>().ReverseMap();
            CreateMap<Media, MediaDto>().ReverseMap();
            CreateMap<MediaGenre, MediaGenreDto>().ReverseMap();
            CreateMap<Movie, MovieDto>().ReverseMap();
            CreateMap<Series, SeriesDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserBook, UserBookDto>().ReverseMap();
            CreateMap<UserWatch, UserWatchDto>().ReverseMap();
            CreateMap<MediaGenre, MediaGenreDto>().ReverseMap();
        }
    }
}
